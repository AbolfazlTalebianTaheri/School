using Microsoft.EntityFrameworkCore;
using School.Application.Repository;
using School.Domain.Entitys;

namespace School.Infrastructure.Persistencies.EfCore.PostgerSql.Repository
{
    public class AcademicYearRepository(SchoolDbContext dbContext)
        : RepositoryBase<AcademicYear, ushort>(dbContext), IAcademicYearRepository
    {
        public async Task<IReadOnlyList<AcademicYear>> GetAllOrderedAsync(CancellationToken cancellationToken = default) =>
            await _set.Where(x => !x.IsDeleted).OrderByDescending(x => x.StartDate).ToListAsync(cancellationToken);

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default) =>
            await _set.AnyAsync(x => !x.IsDeleted && x.Title == title, cancellationToken);
    }
}
