using School.Application.DTOs;
using School.Application.Repository;
using School.Domain.Entitys;
using School.Domain.Exceptions;

namespace School.Application.Service
{
    public class AcademicYearService(IAcademicYearRepository academicYearRepository)
    {
        public async Task<IReadOnlyList<AcademicYearDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
            (await academicYearRepository.GetAllOrderedAsync(cancellationToken)).Select(ToDto).ToList();

        public async Task<AcademicYearDto> CreateAsync(CreateAcademicYearDto dto, CancellationToken cancellationToken = default)
        {
            var year = new AcademicYear(dto.Title, dto.StartDate, dto.EndDate);

            var existing = await academicYearRepository.GetAllOrderedAsync(cancellationToken);

            if (existing.Any(x => x.Title == year.Title))
                throw new DuplicateAcademicYearException("سال تحصیلی با این عنوان قبلاً ثبت شده است.");

            var overlapping = existing.FirstOrDefault(x => x.Overlaps(year.StartDate, year.EndDate));
            if (overlapping is not null)
                throw new DuplicateAcademicYearException($"بازه‌ی این سال تحصیلی با «{overlapping.Title}» هم‌پوشانی دارد.");

            // اولین سال ثبت‌شده خودکار جاری می‌شود
            if (dto.MakeCurrent || existing.All(x => !x.IsCurrent))
            {
                foreach (var other in existing.Where(x => x.IsCurrent))
                    other.SetCurrent(false);

                year.SetCurrent(true);
            }

            await academicYearRepository.CreateAsync(year, cancellationToken);
            await academicYearRepository.SaveChangeAsync(cancellationToken);

            return ToDto(year);
        }

        public async Task SetCurrentAsync(ushort id, CancellationToken cancellationToken = default)
        {
            var existing = await academicYearRepository.GetAllOrderedAsync(cancellationToken);
            var target = existing.FirstOrDefault(x => x.Id == id)
                ?? throw new EntityNotFoundException(nameof(AcademicYear), id);

            foreach (var year in existing)
                year.SetCurrent(year.Id == target.Id);

            await academicYearRepository.SaveChangeAsync(cancellationToken);
        }

        public async Task DeleteAsync(ushort id, CancellationToken cancellationToken = default)
        {
            var year = await academicYearRepository.GetByIdAsync(id, cancellationToken);
            if (year is null || year.IsDeleted)
                throw new EntityNotFoundException(nameof(AcademicYear), id);

            if (year.IsCurrent)
                throw new CannotDeleteCurrentAcademicYearException("سال تحصیلی جاری قابل حذف نیست؛ ابتدا سال دیگری را جاری کنید.");

            await academicYearRepository.DeleteAsync(id, cancellationToken);
            await academicYearRepository.SaveChangeAsync(cancellationToken);
        }

        private static AcademicYearDto ToDto(AcademicYear x) => new()
        {
            Id = x.Id,
            Title = x.Title,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            IsCurrent = x.IsCurrent
        };
    }
}
