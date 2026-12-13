using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Api.Constants;
using School.Api.Contracts;
using School.Api.Contracts.TeachingClass;
using School.Application.DTOs;
using School.Application.InterFaces;
using School.Application.Service;
using School.Domain.Exceptions;

namespace School.Api.Controllers.V1
{
    [ApiVersion(1.0)]
    public class TeachingClassController(
        ITeachingClassService teachingClassService,
        UserService userService,
        IMapper mapper) : BaseController
    {
        // خطاها (کلاس پیدا نشد، تکراری، ناهماهنگ و ...) به‌صورت Exception از سرویس می‌آیند
        // و در ExceptionHandlingMiddleware به کد HTTP مناسب تبدیل می‌شوند.

        private ushort RequireUserId() =>
            CurrentUserId ?? throw new InvalidUserIdentityException("شناسه‌ی کاربر در توکن معتبر نیست.");

        // ======================= مدیر =======================

        [Authorize(Roles = "Admin")]
        [HttpPost(TeachingClassUriConstants.Create)]
        public async Task<ApiResult<TeachingClassResponse>> Create(CreateTeachingClassRequest request, CancellationToken cancellationToken)
        {
            var created = await teachingClassService.CreateAsync(mapper.Map<CreateTeachingClassDto>(request), cancellationToken);
            return ApiResult<TeachingClassResponse>.Succeeded(mapper.Map<TeachingClassResponse>(created));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet(TeachingClassUriConstants.GetAll)]
        public async Task<ApiResult<IReadOnlyList<TeachingClassResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var classes = await teachingClassService.GetAllAsync(cancellationToken);
            return ApiResult<IReadOnlyList<TeachingClassResponse>>.Succeeded(
                mapper.Map<IReadOnlyList<TeachingClassResponse>>(classes));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet(TeachingClassUriConstants.GetTeachers)]
        public async Task<ApiResult<IReadOnlyList<TeacherResponse>>> GetTeachers(CancellationToken cancellationToken)
        {
            var teachers = await userService.GetAllTeachersAsync(cancellationToken);
            return ApiResult<IReadOnlyList<TeacherResponse>>.Succeeded(
                mapper.Map<IReadOnlyList<TeacherResponse>>(teachers));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete(TeachingClassUriConstants.Delete)]
        public async Task<ApiResult> Delete(ushort id, CancellationToken cancellationToken)
        {
            await teachingClassService.DeleteAsync(id, cancellationToken);
            return ApiResult.NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost(TeachingClassUriConstants.AddStudents)]
        public async Task<ApiResult<int>> AddStudents(ushort id, AddStudentsToClassRequest request, CancellationToken cancellationToken)
        {
            var dto = mapper.Map<AddStudentsToClassDto>(request);
            dto.TeachingClassId = id;

            var added = await teachingClassService.AddStudentsAsync(dto, cancellationToken);
            return ApiResult<int>.Succeeded(added);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete(TeachingClassUriConstants.RemoveStudent)]
        public async Task<ApiResult> RemoveStudent(ushort classId, ushort studentId, CancellationToken cancellationToken)
        {
            await teachingClassService.RemoveStudentAsync(classId, studentId, cancellationToken);
            return ApiResult.NoContent();
        }

        // ======================= مدیر و معلم =======================

        [Authorize(Roles = "Admin,Teacher")]
        [HttpGet(TeachingClassUriConstants.GetStudents)]
        public async Task<ApiResult<IReadOnlyList<TeachingClassStudentResponse>>> GetStudents(ushort id, CancellationToken cancellationToken)
        {
            // معلم فقط دانش‌آموزان کلاس‌های خودش را می‌بیند
            ushort? teacherId = User.IsInRole("Teacher") ? RequireUserId() : null;

            var students = await teachingClassService.GetClassStudentsAsync(id, teacherId, cancellationToken);
            return ApiResult<IReadOnlyList<TeachingClassStudentResponse>>.Succeeded(
                mapper.Map<IReadOnlyList<TeachingClassStudentResponse>>(students));
        }

        // ======================= معلم =======================

        [Authorize(Roles = "Teacher")]
        [HttpGet(TeachingClassUriConstants.GetMyClasses)]
        public async Task<ApiResult<IReadOnlyList<TeachingClassResponse>>> GetMyClasses(CancellationToken cancellationToken)
        {
            var classes = await teachingClassService.GetTeacherClassesAsync(RequireUserId(), cancellationToken);
            return ApiResult<IReadOnlyList<TeachingClassResponse>>.Succeeded(
                mapper.Map<IReadOnlyList<TeachingClassResponse>>(classes));
        }

        [Authorize(Roles = "Teacher")]
        [HttpGet(TeachingClassUriConstants.GetAttendance)]
        public async Task<ApiResult<ClassAttendanceSheetResponse>> GetAttendance(ushort id, [FromQuery] DateOnly date, CancellationToken cancellationToken)
        {
            var sheet = await teachingClassService.GetAttendanceSheetAsync(RequireUserId(), id, date, cancellationToken);
            return ApiResult<ClassAttendanceSheetResponse>.Succeeded(mapper.Map<ClassAttendanceSheetResponse>(sheet));
        }

        // ======================= والدین =======================

        [Authorize(Roles = "Parent")]
        [HttpGet(TeachingClassUriConstants.GetMyStudentAttendance)]
        public async Task<ApiResult<IReadOnlyList<StudentClassAttendanceResponse>>> GetMyStudentAttendance([FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken cancellationToken)
        {
            // فقط دانش‌آموزِ همین نشست (student_id توکن)؛ والد هیچ شناسه‌ای نمی‌فرستد
            var records = await teachingClassService.GetStudentAttendanceAsync(OwnStudentIds, from, to, cancellationToken);
            return ApiResult<IReadOnlyList<StudentClassAttendanceResponse>>.Succeeded(
                mapper.Map<IReadOnlyList<StudentClassAttendanceResponse>>(records));
        }

        [Authorize(Roles = "Teacher")]
        [HttpPut(TeachingClassUriConstants.SaveAttendance)]
        public async Task<ApiResult> SaveAttendance(ushort id, [FromQuery] DateOnly date, SaveClassAttendanceRequest request, CancellationToken cancellationToken)
        {
            var items = mapper.Map<List<ClassAttendanceItemDto>>(request.Items);
            await teachingClassService.SaveAttendanceAsync(RequireUserId(), id, date, items, cancellationToken);
            return ApiResult.NoContent();
        }
    }
}
