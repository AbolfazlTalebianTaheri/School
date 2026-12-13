using School.Domain.Entitys;

namespace School.Application.Repository
{
    public interface IAcademicYearRepository : IRepository<AcademicYear, ushort>
    {
        Task<IReadOnlyList<AcademicYear>> GetAllOrderedAsync(CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
