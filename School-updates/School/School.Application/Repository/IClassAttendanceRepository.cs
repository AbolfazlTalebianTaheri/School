using School.Domain.Entitys;

namespace School.Application.Repository
{
    public interface IClassAttendanceRepository : IRepository<ClassAttendance, int>
    {
        Task<IReadOnlyList<ClassAttendance>> GetByClassAndDateAsync(ushort teachingClassId, DateOnly date, CancellationToken cancellationToken = default);
        Task AddRangeAsync(IEnumerable<ClassAttendance> records, CancellationToken cancellationToken = default);
    }
}
