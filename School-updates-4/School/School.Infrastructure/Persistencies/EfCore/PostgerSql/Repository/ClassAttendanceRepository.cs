using Microsoft.EntityFrameworkCore;
using School.Application.Repository;
using School.Domain.Entitys;

namespace School.Infrastructure.Persistencies.EfCore.PostgerSql.Repository
{
    public class ClassAttendanceRepository(SchoolDbContext dbContext)
        : RepositoryBase<ClassAttendance, int>(dbContext), IClassAttendanceRepository
    {
        public async Task<IReadOnlyList<ClassAttendance>> GetByClassAndDateAsync(ushort teachingClassId, DateOnly date, CancellationToken cancellationToken = default) =>
            await _set
                .Where(x => x.TeachingClassId == teachingClassId && x.Date == date)
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<ClassAttendance>> GetByStudentsAndRangeAsync(IReadOnlyCollection<ushort> studentIds, DateOnly from, DateOnly to, CancellationToken cancellationToken = default) =>
            await _set
                .AsNoTracking()
                .Include(x => x.TeachingClass)
                    .ThenInclude(c => c.Lesson)
                .Where(x => studentIds.Contains(x.StudentId) && x.Date >= from && x.Date <= to)
                .OrderByDescending(x => x.Date)
                .ThenBy(x => x.TeachingClass.ClassName)
                .ToListAsync(cancellationToken);

        public async Task AddRangeAsync(IEnumerable<ClassAttendance> records, CancellationToken cancellationToken = default) =>
            await _set.AddRangeAsync(records, cancellationToken);
    }
}
