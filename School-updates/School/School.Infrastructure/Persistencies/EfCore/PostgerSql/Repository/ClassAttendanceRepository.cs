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

        public async Task AddRangeAsync(IEnumerable<ClassAttendance> records, CancellationToken cancellationToken = default) =>
            await _set.AddRangeAsync(records, cancellationToken);
    }
}
