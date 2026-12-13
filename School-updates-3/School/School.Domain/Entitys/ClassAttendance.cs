using School.Domain.Enums;
using School.Domain.Exceptions;
using System;

namespace School.Domain.Entitys
{
    /// <summary>حضور و غیاب یک دانش‌آموز در یک کلاس درسی برای یک تاریخ (لیست کاغذی دیجیتال معلم).</summary>
    public class ClassAttendance : BaseClass<int>
    {
        public ushort TeachingClassId { get; private set; }
        public TeachingClass TeachingClass { get; private set; } = null!;

        public ushort StudentId { get; private set; }
        public Student Student { get; private set; } = null!;

        public DateOnly Date { get; private set; }
        public ClassAttendanceStatus Status { get; private set; }
        public int? DelayMinutes { get; private set; }

        private ClassAttendance() { }

        public ClassAttendance(ushort teachingClassId, ushort studentId, DateOnly date, ClassAttendanceStatus status, int? delayMinutes)
        {
            TeachingClassId = teachingClassId;
            StudentId = studentId;
            Date = date;
            Mark(status, delayMinutes);
        }

        public void Mark(ClassAttendanceStatus status, int? delayMinutes)
        {
            if (!Enum.IsDefined(status))
                throw new InvalidClassAttendanceException("وضعیت حضور و غیاب نامعتبر است.");

            if (status == ClassAttendanceStatus.Late)
            {
                if (delayMinutes is null or < 1 or > 240)
                    throw new InvalidClassAttendanceException("دقیقه‌ی تاخیر باید بین ۱ تا ۲۴۰ باشد.");

                DelayMinutes = delayMinutes;
            }
            else
            {
                DelayMinutes = null;
            }

            Status = status;
        }
    }
}
