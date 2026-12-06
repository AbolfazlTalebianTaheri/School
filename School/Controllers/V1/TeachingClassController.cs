
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Api.Constants;
using School.Api.Contracts;
using School.Api.Contracts.TeachingClass;
using School.Application.DTOs;
using School.Application.InterFaces;
using System.Security.Claims;

namespace School.Api.Controllers.V1
{
    [ApiVersion(1.0)]
    public class TeachingClassController(
        ITeachingClassService teachingClassService,
        IMapper mapper) : BaseController
    {
        // ایجاد کلاس - فقط مدیر
        [Authorize(Roles = "Admin")]
        [HttpPost(TeachingClassUriConstants.Create)]
        public async Task<ApiResult> Create(
            CreateTeachingClassRequest request,
            CancellationToken cancellationToken)
        {
            var dto = mapper.Map<CreateTeachingClassDto>(request);

            var result = await teachingClassService.CreateAsync(
                dto,
                cancellationToken);

            if (!result.Succeeded)
                return ApiResult.Failed(
                    new { message = result.Error },
                    StatusCodes.Status400BadRequest);

            return ApiResult.NoContent();
        }

        // دریافت کلاس‌های دبیر واردشده
        [Authorize(Roles = "Teacher")]
        [HttpGet(TeachingClassUriConstants.GetMyClasses)]
        public async Task<ApiResult<IReadOnlyList<TeachingClassResponse>>>
            GetMyClasses(CancellationToken cancellationToken)
        {
            if (!TryGetTeacherId(out var teacherId))
                return ApiResult<IReadOnlyList<TeachingClassResponse>>
                    .Failed(
                        new { message = "شناسه دبیر در توکن معتبر نیست." },
                        StatusCodes.Status401Unauthorized);

            var result = await teachingClassService.GetTeacherClassesAsync(
                teacherId,
                cancellationToken);

            if (!result.Succeeded || result.Data is null)
                return ApiResult<IReadOnlyList<TeachingClassResponse>>
                    .Failed(
                        new { message = result.Error },
                        StatusCodes.Status400BadRequest);

            var response =
                mapper.Map<IReadOnlyList<TeachingClassResponse>>(
                    result.Data);

            return ApiResult<IReadOnlyList<TeachingClassResponse>>
                .Succeeded(response);
        }

        // دریافت دانش‌آموزان کلاس
        [Authorize(Roles = "Teacher")]
        [HttpGet(TeachingClassUriConstants.GetStudents)]
        public async Task<ApiResult<IReadOnlyList<TeachingClassStudentResponse>>>
            GetStudents(
                ushort id,
                CancellationToken cancellationToken)
        {
            if (!TryGetTeacherId(out var teacherId))
                return ApiResult<IReadOnlyList<TeachingClassStudentResponse>>
                    .Failed(
                        new { message = "شناسه دبیر در توکن معتبر نیست." },
                        StatusCodes.Status401Unauthorized);

            var result = await teachingClassService.GetClassStudentsAsync(
                teacherId,
                id,
                cancellationToken);

            if (!result.Succeeded || result.Data is null)
                return ApiResult<IReadOnlyList<TeachingClassStudentResponse>>
                    .Failed(
                        new { message = result.Error },
                        StatusCodes.Status404NotFound);

            var response =
                mapper.Map<IReadOnlyList<TeachingClassStudentResponse>>(
                    result.Data);

            return ApiResult<IReadOnlyList<TeachingClassStudentResponse>>
                .Succeeded(response);
        }

        // اضافه کردن دانش‌آموز به کلاس
        [Authorize(Roles = "Teacher")]
        [HttpPost(TeachingClassUriConstants.AddStudent)]
        public async Task<ApiResult> AddStudent(
            ushort id,
            AddStudentToClassRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetTeacherId(out var teacherId))
                return ApiResult.Failed(
                    new { message = "شناسه دبیر در توکن معتبر نیست." },
                    StatusCodes.Status401Unauthorized);

            var dto = mapper.Map<AddStudentToClassDto>(request);
            dto.TeachingClassId = id;

            var result = await teachingClassService.AddStudentAsync(
                teacherId,
                dto,
                cancellationToken);

            if (!result.Succeeded)
                return ApiResult.Failed(
                    new { message = result.Error },
                    StatusCodes.Status400BadRequest);

            return ApiResult.NoContent();
        }

        // حذف دانش‌آموز از کلاس
        [Authorize(Roles = "Teacher")]
        [HttpDelete(TeachingClassUriConstants.RemoveStudent)]
        public async Task<ApiResult> RemoveStudent(
            ushort classId,
            ushort studentId,
            CancellationToken cancellationToken)
        {
            if (!TryGetTeacherId(out var teacherId))
                return ApiResult.Failed(
                    new { message = "شناسه دبیر در توکن معتبر نیست." },
                    StatusCodes.Status401Unauthorized);

            var result = await teachingClassService.RemoveStudentAsync(
                teacherId,
                classId,
                studentId,
                cancellationToken);

            if (!result.Succeeded)
                return ApiResult.Failed(
                    new { message = result.Error },
                    StatusCodes.Status400BadRequest);

            return ApiResult.NoContent();
        }

        // استخراج شناسه دبیر از JWT
        private bool TryGetTeacherId(out ushort teacherId)
        {
            teacherId = default;

            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                User.FindFirstValue("sub");

            return ushort.TryParse(userId, out teacherId);
        }
    }
}
