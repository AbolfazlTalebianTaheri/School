using School.Domain.Entitys;

namespace School.Application.Repository
{
    public interface IClassAttendanceRepository : IRepository<ClassAttendance, int>
    {
        Task<IReadOnlyList<ClassAttendance>> GetByClassAndDateAsync(ushort teachingClassId, DateOnly date, CancellationToken cancellationToken = default);
        Task AddRangeAsync(IEnumerable<ClassAttendance> records, CancellationToken cancellationToken = default);
        /// <summary>سوابق حضور و غیاب کلاسی چند دانش‌آموز در یک بازه‌ی تاریخ (برای پنل والدین)</summary>
        Task<IReadOnlyList<ClassAttendance>> GetByStudentsAndRangeAsync(IReadOnlyCollection<ushort> studentIds, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
    }
}
