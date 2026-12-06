using School.Application.DTOs;
namespace School.Application.InterFaces
{
    public interface ITeachingClassService
    {
        Task<ServiceResult> CreateAsync(CreateTeachingClassDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult> AddStudentAsync(ushort teacherId, AddStudentToClassDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult> RemoveStudentAsync(ushort teacherId, ushort teachingClassId, ushort studentId, CancellationToken cancellationToken = default);
        Task<ServiceResult<IReadOnlyList<TeachingClassDto>>>
            GetTeacherClassesAsync(ushort teacherId, CancellationToken cancellationToken = default);
        Task<ServiceResult<IReadOnlyList<TeachingClassStudentDto>>>
            GetClassStudentsAsync(ushort teacherId, ushort teachingClassId, CancellationToken cancellationToken = default);
    }
}
