
using School.Application.DTOs;
using School.Application.InterFaces;
using School.Application.Interfaces;
using School.Application.Repository;
using School.Domain.Entitys;
using School.Domain.Enums;
using School.Domain.Exceptions;

namespace School.Application.Service
{
    public class TeachingClassService(ITeachingClassRepository teachingClassRepository, IStudentRepository studentRepository, ILessonRepository lessonRepository, IUserRepository userRepository, IClassAttendanceRepository classAttendanceRepository, ICacheService cacheService) : ITeachingClassService
    {
        private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(10);
        // ======================= مدیر =======================
        public async Task<TeachingClassDto> CreateAsync(CreateTeachingClassDto dto, CancellationToken cancellationToken = default)
        {
            var className = (dto.ClassName ?? string.Empty).Trim();
            if (className.Length is < 2 or > 100)
                throw new InvalidTeachingClassException("نام کلاس باید بین ۲ تا ۱۰۰ حرف باشد.");
            var teacher = await userRepository.GetByIdTeacherAsync(dto.TeacherId, cancellationToken)
                ?? throw new EntityNotFoundException("Teacher", dto.TeacherId);
            var lesson = await lessonRepository.GetByIdAsync(dto.LessonId, cancellationToken)
                ?? throw new EntityNotFoundException(nameof(Lesson), dto.LessonId);
            if (await teachingClassRepository.ExistsAsync(teacher.Id, lesson.Id, className, cancellationToken))
                throw new DuplicateTeachingClassException("برای این معلم و درس، کلاسی با همین نام قبلاً ثبت شده است.");
            var students = await ResolveStudentsAsync(dto.StudentSelection, dto.StudentCodes, lesson, cancellationToken);
            var teachingClass = new TeachingClass(className, teacher, lesson);
            teachingClass.AddStudents(students);
            await teachingClassRepository.CreateAsync(teachingClass, cancellationToken);
            await teachingClassRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(teacher.Id, cancellationToken);
            return ToDto(teachingClass, teacher.UserName, students.Count);
        }
        public async Task<IReadOnlyList<TeachingClassDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            const string cacheKey = "teaching-classes:all";
            var cachedClasses = await cacheService.GetAsync<List<TeachingClassDto>>(cacheKey, cancellationToken);
            if (cachedClasses is not null) return cachedClasses;
            var classes = await teachingClassRepository.GetAllWithDetailsAsync(cancellationToken);
            var result = classes
                .Select(x => ToDto(x, x.Teacher?.UserName, x.Enrollments.Count(e => !e.IsDeleted))).ToList();
            await cacheService.SetAsync(cacheKey, result, CacheExpiration, cancellationToken);
            return result;
        }
        public async Task DeleteAsync(ushort teachingClassId, CancellationToken cancellationToken = default)
        {
            var teachingClass = await teachingClassRepository.GetByIdAsync(teachingClassId, cancellationToken)
                ?? throw new EntityNotFoundException(nameof(TeachingClass), teachingClassId);
            await teachingClassRepository.DeleteAsync(teachingClass.Id, cancellationToken);
            await teachingClassRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(teachingClass.TeacherId, cancellationToken);
        }
        public async Task<int> AddStudentsAsync(AddStudentsToClassDto dto, CancellationToken cancellationToken = default)
        {
            var teachingClass = await teachingClassRepository.GetWithEnrollmentsAsync(
                dto.TeachingClassId, cancellationToken)
                ?? throw new EntityNotFoundException(nameof(TeachingClass), dto.TeachingClassId);
            var students = await ResolveStudentsAsync(dto.Mode, dto.StudentCodes, teachingClass.Lesson, cancellationToken);
            var before = teachingClass.Enrollments.Count(e => !e.IsDeleted);
            teachingClass.AddStudents(students);
            var after = teachingClass.Enrollments.Count(e => !e.IsDeleted);
            await teachingClassRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(teachingClass.TeacherId, cancellationToken);
            return after - before;
        }
        public async Task RemoveStudentAsync(ushort teachingClassId, ushort studentId, CancellationToken cancellationToken = default)
        {
            var teachingClass = await teachingClassRepository.GetWithEnrollmentsAsync(teachingClassId, cancellationToken)
                ?? throw new EntityNotFoundException(nameof(TeachingClass), teachingClassId);
            var student = await studentRepository.GetByIdAsync(studentId, cancellationToken)
                ?? throw new EntityNotFoundException(nameof(Student), studentId);
            if (!teachingClass.RemoveStudent(student))
                throw new StudentNotInClassException("این دانش‌آموز عضو کلاس موردنظر نیست.");
            await teachingClassRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(teachingClass.TeacherId, cancellationToken);
        }
        // ======================= مدیر و معلم =======================
        public async Task<IReadOnlyList<TeachingClassStudentDto>> GetClassStudentsAsync(ushort teachingClassId, ushort? teacherId, CancellationToken cancellationToken = default)
        {
            var teachingClass = teacherId is ushort ownerId
                ? await teachingClassRepository.GetWithEnrollmentsByTeacherAsync(teachingClassId, ownerId, cancellationToken)
                : await teachingClassRepository.GetWithEnrollmentsAsync(teachingClassId, cancellationToken);
            if (teachingClass is null)
                throw new EntityNotFoundException(nameof(TeachingClass), teachingClassId);
            return ActiveStudents(teachingClass)
                .Select(s => new TeachingClassStudentDto
                {
                    StudentId = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    StudentCode = s.StudentCode
                }).ToList();
        }
        // ======================= معلم =======================
        public async Task<IReadOnlyList<TeachingClassDto>> GetTeacherClassesAsync(ushort teacherId, CancellationToken cancellationToken = default)
        {
            var cacheKey = $"teaching-classes:teacher:{teacherId}";
            var cachedClasses =
                await cacheService.GetAsync<List<TeachingClassDto>>(
                    cacheKey, cancellationToken);
            if (cachedClasses is not null)
                return cachedClasses;
            var classes = await teachingClassRepository.GetByTeacherIdAsync(
                teacherId, cancellationToken);
            var result = classes.Select(x => ToDto(x, x.Teacher?.UserName, x.Enrollments.Count(e => !e.IsDeleted))).ToList();
            await cacheService.SetAsync(cacheKey, result, CacheExpiration, cancellationToken);
            return result;
        }
        public async Task<ClassAttendanceSheetDto> GetAttendanceSheetAsync(ushort teacherId, ushort teachingClassId, DateOnly date, CancellationToken cancellationToken = default)
        {
            ValidateDate(date);
            var teachingClass =
                await teachingClassRepository.GetWithEnrollmentsByTeacherAsync(teachingClassId, teacherId, cancellationToken)
                ?? throw new EntityNotFoundException(nameof(TeachingClass), teachingClassId);
            var records = (await classAttendanceRepository.GetByClassAndDateAsync(teachingClassId, date, cancellationToken)).ToDictionary(x => x.StudentId);
            var rows = ActiveStudents(teachingClass)
                .Select(s =>
                {
                    records.TryGetValue(s.Id, out var record);
                    return new ClassAttendanceRowDto
                    {
                        StudentId = s.Id,
                        FirstName = s.FirstName,
                        LastName = s.LastName,
                        StudentCode = s.StudentCode,
                        Status = record?.Status,
                        DelayMinutes = record?.DelayMinutes
                    };
                }).ToList();
            return new ClassAttendanceSheetDto
            {
                TeachingClassId = teachingClass.Id,
                ClassName = teachingClass.ClassName,
                LessonName = teachingClass.Lesson.LessonName,
                Date = date,
                Rows = rows
            };
        }
        public async Task<IReadOnlyList<StudentClassAttendanceDto>> GetStudentAttendanceAsync(IReadOnlyCollection<ushort> studentIds, DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
        {
            if (from > to)
                throw new InvalidAttendanceDateException("تاریخ شروع نباید بعد از تاریخ پایان باشد.");
            if (to.DayNumber - from.DayNumber > 366)
                throw new InvalidAttendanceDateException("بازه‌ی تاریخ نباید بیشتر از یک سال باشد.");
            if (studentIds.Count == 0)
                return Array.Empty<StudentClassAttendanceDto>();
            var records = await classAttendanceRepository.GetByStudentsAndRangeAsync(studentIds, from, to, cancellationToken);
            return records.Select(r => new StudentClassAttendanceDto
            {
                Date = r.Date,
                ClassName = r.TeachingClass.ClassName,
                LessonName = r.TeachingClass.Lesson.LessonName,
                Status = r.Status,
                DelayMinutes = r.DelayMinutes
            }).ToList();
        }
        public async Task SaveAttendanceAsync(ushort teacherId, ushort teachingClassId, DateOnly date, IReadOnlyList<ClassAttendanceItemDto> items, CancellationToken cancellationToken = default)
        {
            ValidateDate(date);
            if (items is null || items.Count == 0)
                throw new InvalidClassAttendanceException("حداقل یک دانش‌آموز را برای ثبت انتخاب کنید.");
            var teachingClass =
                await teachingClassRepository.GetWithEnrollmentsByTeacherAsync(teachingClassId, teacherId, cancellationToken)
                ?? throw new EntityNotFoundException(nameof(TeachingClass), teachingClassId);
            var memberIds = ActiveStudents(teachingClass).Select(s => s.Id).ToHashSet();
            if (items.Any(i => !memberIds.Contains(i.StudentId)))
                throw new StudentNotInClassException("یکی از دانش‌آموزان انتخاب‌شده عضو این کلاس نیست.");
            var existing = (await classAttendanceRepository.GetByClassAndDateAsync(teachingClassId, date, cancellationToken)).ToDictionary(x => x.StudentId);
            var created = new List<ClassAttendance>();
            foreach (var item in items.GroupBy(i => i.StudentId).Select(g => g.Last()))
            {
                if (existing.TryGetValue(item.StudentId, out var record))
                    record.Mark(item.Status, item.DelayMinutes);
                else
                    created.Add(new ClassAttendance(teachingClassId, item.StudentId, date, item.Status, item.DelayMinutes));
            }
            if (created.Count > 0)
                await classAttendanceRepository.AddRangeAsync(created, cancellationToken);
            await classAttendanceRepository.SaveChangeAsync(cancellationToken);
        }
        // ======================= کمکی‌ها =======================
        private async Task InvalidateCacheAsync(ushort teacherId, CancellationToken cancellationToken = default)
        {
            await cacheService.RemoveAsync("teaching-classes:all", cancellationToken);
            await cacheService.RemoveAsync($"teaching-classes:teacher:{teacherId}", cancellationToken);
        }
        private static IEnumerable<Student> ActiveStudents(TeachingClass teachingClass) => teachingClass.Enrollments
                .Where(e => !e.IsDeleted &&
                            e.Student is not null &&
                            !e.Student.IsDeleted)
                .Select(e => e.Student)
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.FirstName);

        private async Task<IReadOnlyList<Student>> ResolveStudentsAsync(StudentSelectionMode mode, IReadOnlyCollection<int>? codes, Lesson lesson, CancellationToken cancellationToken)
        {
            switch (mode)
            {
                case StudentSelectionMode.AllOfGrade:
                    return await studentRepository.GetByGradeAndFieldAsync(lesson.Grade_Level, lesson.Field_Of_Study, cancellationToken);
                case StudentSelectionMode.ByCodes:
                    var distinct = (codes ?? Array.Empty<int>()).Distinct().ToList();
                    if (distinct.Count == 0)
                        throw new InvalidTeachingClassException("حداقل یک کد دانش‌آموزی وارد کنید.");
                    var students = await studentRepository.GetByStudentCodesAsync(distinct, cancellationToken);
                    var missing = distinct.Except(students.Select(s => s.StudentCode)).ToList();
                    if (missing.Count > 0) throw new StudentCodesNotFoundException(missing);
                    var mismatched = students
                        .Where(s =>
                            s.Grade_Level != lesson.Grade_Level ||
                            s.Field_Of_Study != lesson.Field_Of_Study)
                        .Select(s => s.StudentCode)
                        .ToList();
                    if (mismatched.Count > 0)
                        throw new StudentGradeMismatchException($"کد دانش‌آموزی {string.Join("، ", mismatched)} با پایه یا رشته‌ی درس «{lesson.LessonName}» هماهنگ نیست.");
                    return students;
                default: return Array.Empty<Student>();
            }
        }
        private static void ValidateDate(DateOnly date)
        {
            if (date == default) throw new InvalidAttendanceDateException("تاریخ را مشخص کنید.");
            if (date > DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1))
                throw new InvalidAttendanceDateException("ثبت حضور و غیاب برای تاریخ آینده ممکن نیست.");
        }
        private static TeachingClassDto ToDto(TeachingClass x, string? teacherName, int studentCount) => new()
        {
            Id = x.Id,
            ClassName = x.ClassName,
            LessonId = x.LessonId,
            LessonName = x.Lesson.LessonName,
            Grade_Level = x.Lesson.Grade_Level,
            Field_Of_Study = x.Lesson.Field_Of_Study,
            TeacherId = x.TeacherId,
            TeacherName = teacherName ?? string.Empty,
            StudentCount = studentCount
        };
    }
}