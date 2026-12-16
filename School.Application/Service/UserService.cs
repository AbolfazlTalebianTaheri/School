
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using School.Application.DTOs;
using School.Application.DTOs.User;
using School.Application.Interfaces;
using School.Application.Repository;
using School.Domain.Entitys;
using School.Domain.Enums;
using School.Domain.Exceptions;

namespace School.Application.Service
{
    public class UserService(IUserRepository userRepository,IStudentRepository studentRepository,IPasswordHasher<User> passwordHasher,IMapper mapper,ICacheService cacheService)
    {
        private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(10);
        public async Task CreateAsync(UserRsponseDto entity, CancellationToken cancellationToken)
        {
            if (entity.UserRole == UserRole.Parent)
            {
                if (entity.StudentId is not ushort studentId)
                    throw new EntityNotFoundException(nameof(Student), "student");
                var student = await studentRepository.GetByIdAsync(studentId, cancellationToken);
                if (student is null || student.IsDeleted)
                    throw new EntityNotFoundException(nameof(Student), studentId);
                var parent = mapper.Map<User>(entity);
                parent.AddStudent(student);
                await userRepository.CreateAsync(parent, cancellationToken);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(entity.UserName) && await userRepository.UserNameExistsAsync(entity.UserName, entity.UserRole, cancellationToken))
                {
                    throw new DuplicateUserNameException();
                }
                if (entity.Password is not null)
                    entity.Password = passwordHasher.HashPassword(mapper.Map<User>(entity), entity.Password);
                await userRepository.CreateAsync(mapper.Map<User>(entity), cancellationToken);
            }
            await userRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(cancellationToken: cancellationToken);
        }
        public async Task DeleteAsync(ushort id, CancellationToken cancellationToken = default)
        {
            await userRepository.DeleteAsync(id, cancellationToken);
            await userRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(id, cancellationToken);
        }
        public async Task<IReadOnlyList<UserRsponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            const string cacheKey = "users:all";
            var cachedUsers = await cacheService.GetAsync<List<UserRsponseDto>>(cacheKey, cancellationToken);
            if (cachedUsers is not null) return cachedUsers;
            var users = mapper.Map<List<UserRsponseDto>>(await userRepository.GetAllWithStudentsAsync(cancellationToken));
            await cacheService.SetAsync(cacheKey, users, CacheExpiration, cancellationToken);
            return users;
        }
        public async Task<UserRsponseDto?> GetByIdAsync(ushort id, CancellationToken cancellationToken = default)
        {
            var cacheKey = $"users:{id}";
            var cachedUser = await cacheService.GetAsync<UserRsponseDto>(cacheKey, cancellationToken);
            if (cachedUser is not null) return cachedUser;
            var user = await userRepository.GetByIdAsync(id, cancellationToken);
            if (user is null) return null;
            var userDto = mapper.Map<UserRsponseDto>(user);
            await cacheService.SetAsync(cacheKey, userDto, CacheExpiration, cancellationToken);
            return userDto;
        }
        public async Task UpdateAsync(UserRsponseDto entity, ushort id, CancellationToken cancellationToken = default)
        {
            await userRepository.UpdateAsync(mapper.Map<User>(entity), id, cancellationToken);
            await userRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(id, cancellationToken);
        }
        public async Task<User?> GetByNatioalCodeAsync(
            string nationalCode,
            CancellationToken cancellationToken = default) =>
            await userRepository.GetByNationalCodeAsync(
                nationalCode, cancellationToken);
        public async Task<User?> GetByRoleAndUserNameAsync(UserRole role, string userName, CancellationToken cancellationToken = default) =>
            await userRepository.GetByRoleAndUserNameAsync(role, userName, cancellationToken);
        public async Task<bool> UserNameExistsAsync(string userName, UserRole role, CancellationToken cancellationToken = default) =>
            await userRepository.UserNameExistsAsync(userName, role, cancellationToken);
        public async Task<List<UserRsponseDto>> GetAllTeachersAsync(CancellationToken cancellationToken = default)
        {
            const string cacheKey = "teachers:all";
            var cachedTeachers = await cacheService.GetAsync<List<UserRsponseDto>>(cacheKey, cancellationToken);
            if (cachedTeachers is not null) return cachedTeachers;
            var teachers = mapper.Map<List<UserRsponseDto>>(await userRepository.GetAllTeachersAsync(cancellationToken));
            await cacheService.SetAsync(cacheKey, teachers, CacheExpiration, cancellationToken);
            return teachers;
        }
        public async Task<UserRsponseDto?> GetByIdTeacherAsync(ushort id, CancellationToken cancellationToken = default)
        {
            var cacheKey = $"teachers:{id}";
            var cachedTeacher = await cacheService.GetAsync<UserRsponseDto>(cacheKey, cancellationToken);
            if (cachedTeacher is not null) return cachedTeacher;
            var teacher = await userRepository.GetByIdTeacherAsync(id, cancellationToken);
            if (teacher is null) return null;
            var teacherDto = mapper.Map<UserRsponseDto>(teacher);
            await cacheService.SetAsync(cacheKey, teacherDto, CacheExpiration, cancellationToken);
            return teacherDto;
        }
        private async Task InvalidateCacheAsync(ushort? userId = null, CancellationToken cancellationToken = default)
        {
            await cacheService.RemoveAsync("users:all", cancellationToken);
            await cacheService.RemoveAsync("teachers:all", cancellationToken);
            if (userId.HasValue)
            {
                await cacheService.RemoveAsync($"users:{userId}", cancellationToken);
                await cacheService.RemoveAsync($"teachers:{userId}", cancellationToken);
            }
        }
    }
}