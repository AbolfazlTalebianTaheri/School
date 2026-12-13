using School.Application.DTOs;

namespace School.Application.InterFaces
{
    public interface ITeachingClassService
    {
        // ---- مدیر ----
        Task<TeachingClassDto> CreateAsync(CreateTeachingClassDto dto, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TeachingClassDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task DeleteAsync(ushort teachingClassId, CancellationToken cancellationToken = default);
        Task<int> AddStudentsAsync(AddStudentsToClassDto dto, CancellationToken cancellationToken = default);
        Task RemoveStudentAsync(ushort teachingClassId, ushort studentId, CancellationToken cancellationToken = default);

        // ---- مدیر و معلم ----
        /// <param name="teacherId">اگر داده شود، کلاس باید متعلق به همین معلم باشد.</param>
        Task<IReadOnlyList<TeachingClassStudentDto>> GetClassStudentsAsync(ushort teachingClassId, ushort? teacherId, CancellationToken cancellationToken = default);

        // ---- معلم ----
        Task<IReadOnlyList<TeachingClassDto>> GetTeacherClassesAsync(ushort teacherId, CancellationToken cancellationToken = default);
        Task<ClassAttendanceSheetDto> GetAttendanceSheetAsync(ushort teacherId, ushort teachingClassId, DateOnly date, CancellationToken cancellationToken = default);
        /// <summary>پنل والدین: سوابق حضور و غیاب کلاسیِ دانش‌آموزان وصل‌شده به حساب</summary>
        Task<IReadOnlyList<StudentClassAttendanceDto>> GetStudentAttendanceAsync(IReadOnlyCollection<ushort> studentIds, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
        Task SaveAttendanceAsync(ushort teacherId, ushort teachingClassId, DateOnly date, IReadOnlyList<ClassAttendanceItemDto> items, CancellationToken cancellationToken = default);
    }
}
