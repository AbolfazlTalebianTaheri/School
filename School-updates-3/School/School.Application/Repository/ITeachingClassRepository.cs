using School.Domain.Entitys;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.Repository
{
    public interface ITeachingClassRepository
      : IRepository<TeachingClass, ushort>
    {
        Task<TeachingClass?> GetWithEnrollmentsAsync(ushort id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TeachingClass>> GetByTeacherIdAsync(ushort teacherId, CancellationToken cancellationToken = default);
        Task<TeachingClass?> GetWithActiveStudentsAsync(ushort id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TeachingClass>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(ushort teacherId, ushort lessonId, string className, CancellationToken cancellationToken = default);
        Task<TeachingClass?> GetWithEnrollmentsByTeacherAsync(ushort teachingClassId, ushort teacherId, CancellationToken cancellationToken = default);
    }
}
