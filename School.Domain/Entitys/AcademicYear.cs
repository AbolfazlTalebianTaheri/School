using School.Domain.Exceptions;
using System;

namespace School.Domain.Entitys
{
    /// <summary>سال تحصیلی (مثلاً ۱۴۰۵-۱۴۰۶) با بازه‌ی تاریخ شروع و پایان؛ فقط یکی «جاری» است.</summary>
    public class AcademicYear : BaseClass<ushort>
    {
        public string Title { get; private set; } = null!;
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }
        public bool IsCurrent { get; private set; }

        private AcademicYear() { }

        public AcademicYear(string title, DateOnly startDate, DateOnly endDate)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new InvalidAcademicYearException("عنوان سال تحصیلی نمی‌تواند خالی باشد.");

            if (endDate <= startDate)
                throw new InvalidAcademicYearException("تاریخ پایان باید بعد از تاریخ شروع باشد.");

            if (endDate.DayNumber - startDate.DayNumber > 731)
                throw new InvalidAcademicYearException("بازه‌ی سال تحصیلی نباید بیشتر از دو سال باشد.");

            Title = title.Trim();
            StartDate = startDate;
            EndDate = endDate;
        }

        public bool Overlaps(DateOnly start, DateOnly end) => start <= EndDate && end >= StartDate;

        public void SetCurrent(bool isCurrent) => IsCurrent = isCurrent;
    }
}
