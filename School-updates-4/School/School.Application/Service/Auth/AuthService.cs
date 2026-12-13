using Microsoft.AspNetCore.Identity;
using School.Application.DTOs.Auth;
using School.Application.InterFaces;
using School.Application.Repository;
using School.Domain.Entitys;
using School.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace School.Application.Service.Auth
{
    public class AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher<User> passwordHasher,
        ITokenService tokenService)
    {
        /// <summary>
        /// مدیر/معلم: نام کاربری + رمز عبور — والدین: کد ملی دانش‌آموز.
        /// والد فقط دانش‌آموزی را می‌بیند که با کد ملی او وارد شده است.
        /// </summary>
        public async Task<AuthResult?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
        {
            User? user;
            ushort? studentId = null;

            if (request.UserRole == UserRole.Parent)
            {
                var nationalCode = (request.NationalCode ?? string.Empty).Trim();
                if (!Regex.IsMatch(nationalCode, @"^\d{10}$"))
                    return null;

                user = await userRepository.GetByRoleAndNationalCodeAsync(UserRole.Parent, nationalCode, cancellationToken);
                if (user is null || user.IsDeleted)
                    return null;

                var students = await userRepository.GetStudentsAsync(user.Id, cancellationToken);
                var student = students.FirstOrDefault(s => s.NationalCode == nationalCode);
                if (student is null)
                    return null;

                studentId = student.Id;
            }
            else
            {
                var userName = request.UserName?.Trim();
                if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(request.Password))
                    return null;

                user = await userRepository.GetByRoleAndUserNameAsync(request.UserRole, userName, cancellationToken);
                if (user is null || user.IsDeleted || string.IsNullOrWhiteSpace(user.PassWordHash))
                    return null;
                if (!VerifyPassword(user, request.Password))
                    return null;
            }

            return await IssueAsync(user, request.RememberMe, studentId, cancellationToken);
        }

        /// <summary>
        /// رفرش‌توکن را می‌چرخاند (rotation): توکن قبلی باطل و توکن تازه ساخته می‌شود.
        /// اگر توکن همین الان چرخانده شده باشد (چند تب هم‌زمان) فقط access token جدید می‌دهد.
        /// </summary>
        public async Task<AuthResult?> RefreshAsync(string? refreshToken, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return null;

            var stored = await refreshTokenRepository.GetByHashAsync(tokenService.HashRefreshToken(refreshToken), cancellationToken);
            if (stored is null || stored.IsExpired)
                return null;

            if (stored.IsRevoked)
            {
                if (stored.ReplacedByTokenHash is null)
                    return null; // با خروج باطل شده

                var withinLeeway = stored.RevokedAt.HasValue &&
                    DateTime.UtcNow - stored.RevokedAt.Value <= tokenService.RefreshReuseLeeway;
                if (!withinLeeway)
                {
                    // استفاده‌ی دوباره از توکن چرخانده‌شده = احتمال سرقت؛ همه‌ی نشست‌های کاربر بسته می‌شود
                    await refreshTokenRepository.RevokeAllForUserAsync(stored.UserId, cancellationToken);
                    await refreshTokenRepository.SaveChangesAsync(cancellationToken);
                    return null;
                }

                var concurrentUser = await userRepository.GetByIdAsync(stored.UserId, cancellationToken);
                if (concurrentUser is null || concurrentUser.IsDeleted)
                    return null;

                var concurrentAccess = await CreateAccessTokenAsync(concurrentUser, stored.StudentId, cancellationToken);
                if (concurrentAccess is null)
                    return null;

                return new AuthResult(
                    new LoginResponse { UserId = concurrentUser.Id, AccessToken = concurrentAccess },
                    string.Empty, // کوکی تغییر نمی‌کند (تب دیگر قبلاً کوکی جدید را گرفته)
                    stored.ExpiresAt,
                    stored.IsPersistent);
            }

            var user = await userRepository.GetByIdAsync(stored.UserId, cancellationToken);
            var accessToken = user is null || user.IsDeleted
                ? null
                : await CreateAccessTokenAsync(user, stored.StudentId, cancellationToken);

            if (user is null || accessToken is null)
            {
                // کاربر یا دانش‌آموزِ وصل‌شده دیگر معتبر نیست
                stored.Revoke();
                await refreshTokenRepository.SaveChangesAsync(cancellationToken);
                return null;
            }

            var newRefreshToken = tokenService.GenerateRefreshToken();
            var newHash = tokenService.HashRefreshToken(newRefreshToken);
            var expiresAt = tokenService.GetRefreshTokenExpiresAtUtc(stored.IsPersistent);

            stored.Revoke(newHash);
            await refreshTokenRepository.AddAsync(
                new RefreshToken(newHash, user.Id, expiresAt, stored.IsPersistent, stored.StudentId),
                cancellationToken);
            await refreshTokenRepository.SaveChangesAsync(cancellationToken);

            return new AuthResult(
                new LoginResponse { UserId = user.Id, AccessToken = accessToken },
                newRefreshToken,
                expiresAt,
                stored.IsPersistent);
        }

        public async Task LogoutAsync(string? refreshToken, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return;

            var stored = await refreshTokenRepository.GetByHashAsync(tokenService.HashRefreshToken(refreshToken), cancellationToken);
            if (stored is null || stored.IsRevoked)
                return;

            stored.Revoke();
            await refreshTokenRepository.SaveChangesAsync(cancellationToken);
        }

        public async Task LogoutAllAsync(ushort userId, CancellationToken cancellationToken = default)
        {
            await refreshTokenRepository.RevokeAllForUserAsync(userId, cancellationToken);
            await refreshTokenRepository.SaveChangesAsync(cancellationToken);
        }

        private bool VerifyPassword(User user, string password)
        {
            try
            {
                return passwordHasher.VerifyHashedPassword(user, user.PassWordHash!, password) != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                return false; // رمزی که قبلاً بدون هش ذخیره شده
            }
        }

        private async Task<AuthResult?> IssueAsync(User user, bool isPersistent, ushort? studentId, CancellationToken cancellationToken)
        {
            var accessToken = await CreateAccessTokenAsync(user, studentId, cancellationToken);
            if (accessToken is null)
                return null;

            var refreshToken = tokenService.GenerateRefreshToken();
            var expiresAt = tokenService.GetRefreshTokenExpiresAtUtc(isPersistent);

            await refreshTokenRepository.AddAsync(
                new RefreshToken(tokenService.HashRefreshToken(refreshToken), user.Id, expiresAt, isPersistent, studentId),
                cancellationToken);
            await refreshTokenRepository.SaveChangesAsync(cancellationToken);

            return new AuthResult(
                new LoginResponse { UserId = user.Id, AccessToken = accessToken },
                refreshToken,
                expiresAt,
                isPersistent);
        }

        /// <summary>
        /// مدیر/معلم: توکن عادی. والد: فقط دانش‌آموز همین نشست (student_id) در توکن می‌آید؛
        /// اگر آن دانش‌آموز دیگر به حساب وصل نباشد، null برمی‌گردد.
        /// </summary>
        private async Task<string?> CreateAccessTokenAsync(User user, ushort? studentId, CancellationToken cancellationToken)
        {
            if (user.UserRole != UserRole.Parent)
                return tokenService.GenerateAccessToken(user.Id.ToString(), user.UserName ?? $"user-{user.Id}", user.UserRole.ToString());

            if (studentId is not ushort sessionStudentId)
                return null;

            var students = await userRepository.GetStudentsAsync(user.Id, cancellationToken);
            var student = students.FirstOrDefault(s => s.Id == sessionStudentId);
            if (student is null)
                return null;

            return tokenService.GenerateAccessToken(
                user.Id.ToString(),
                $"والد {student.FirstName} {student.LastName}",
                user.UserRole.ToString(),
                new[] { student.Id });
        }
    }
}
