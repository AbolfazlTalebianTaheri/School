
using School.Application.DTOs;
using School.Application.InterFaces;
using School.Application.Repository;
using School.Domain.Entitys;

public class TeachingClassService(ITeachingClassRepository teachingClassRepository, IStudentRepository studentRepository, ILessonRepository lessonRepository, IUserRepository userRepository) : ITeachingClassService
{
    public async Task<ServiceResult> CreateAsync(CreateTeachingClassDto dto, CancellationToken cancellationToken = default)
    {
        var teacher = await userRepository.GetByIdTeacherAsync(
            dto.TeacherId,
            cancellationToken);
        if (teacher is null)
            return ServiceResult.Failure("دبیر موردنظر پیدا نشد.");
        var lesson = await lessonRepository.GetByIdAsync(
            dto.LessonId,
            cancellationToken);
        if (lesson is null)
            return ServiceResult.Failure("درس موردنظر پیدا نشد.");
        var students = await studentRepository.GetByGradeAndFieldAsync(
            lesson.Grade_Level,
            lesson.Field_Of_Study,
            cancellationToken);
        var teachingClass = new TeachingClass(
            dto.ClassName,
            teacher,
            lesson);
        teachingClass.AddStudents(students);
        await teachingClassRepository.CreateAsync(
            teachingClass,
            cancellationToken);
        await teachingClassRepository.SaveChangeAsync(
            cancellationToken);
        return ServiceResult.Success();
    }
    public async Task<ServiceResult> AddStudentAsync(ushort teacherId, AddStudentToClassDto dto, CancellationToken cancellationToken = default)
    {
        var teachingClass =
            await teachingClassRepository.GetWithEnrollmentsByTeacherAsync(
                dto.TeachingClassId,
                teacherId,
                cancellationToken);
        if (teachingClass is null)
            return ServiceResult.Failure("کلاس موردنظر پیدا نشد یا دسترسی به آن ندارید.");
        var student = await studentRepository.GetByIdAsync(
            dto.StudentId,
            cancellationToken);
        if (student is null)
            return ServiceResult.Failure("دانش‌آموز موردنظر پیدا نشد.");
        try
        {
            teachingClass.AddStudent(student);
            await teachingClassRepository.SaveChangeAsync(
                cancellationToken);
            return ServiceResult.Success();
        }
        catch (InvalidOperationException ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }
    public async Task<ServiceResult> RemoveStudentAsync(ushort teacherId, ushort teachingClassId, ushort studentId, CancellationToken cancellationToken = default)
    {
        var teachingClass =
            await teachingClassRepository.GetWithEnrollmentsByTeacherAsync(
                teachingClassId,
                teacherId,
                cancellationToken);
        if (teachingClass is null)
            return ServiceResult.Failure("کلاس موردنظر پیدا نشد یا دسترسی به آن ندارید.");
        var student = await studentRepository.GetByIdAsync(
            studentId,
            cancellationToken);
        if (student is null)
            return ServiceResult.Failure("دانش‌آموز موردنظر پیدا نشد.");
        var removed = teachingClass.RemoveStudent(student);
        if (!removed)
            return ServiceResult.Failure("این دانش‌آموز عضو کلاس موردنظر نیست.");
        await teachingClassRepository.SaveChangeAsync(
            cancellationToken);
        return ServiceResult.Success();
    }
    public async Task<ServiceResult<IReadOnlyList<TeachingClassDto>>> GetTeacherClassesAsync(ushort teacherId, CancellationToken cancellationToken = default)
    {
        var classes = await teachingClassRepository.GetByTeacherIdAsync(
            teacherId,
            cancellationToken);
        var result = classes.Select(x => new TeachingClassDto
        {
            Id = x.Id,
            ClassName = x.ClassName,
            LessonName = x.Lesson.LessonName,
            Grade_Level = x.Lesson.Grade_Level,
            Field_Of_Study = x.Lesson.Field_Of_Study
        }).ToList();
        return ServiceResult<IReadOnlyList<TeachingClassDto>>.Success(result);
    }
    public async Task<ServiceResult<IReadOnlyList<TeachingClassStudentDto>>>
        GetClassStudentsAsync(ushort teacherId, ushort teachingClassId, CancellationToken cancellationToken = default)
    {
        var teachingClass =
            await teachingClassRepository.GetWithEnrollmentsByTeacherAsync(
                teachingClassId,
                teacherId,
                cancellationToken);
        if (teachingClass is null)
            return ServiceResult<IReadOnlyList<TeachingClassStudentDto>>.Failure("کلاس موردنظر پیدا نشد یا دسترسی به آن ندارید.");
        var students = teachingClass.Enrollments
            .Where(x => !x.IsDeleted && !x.Student.IsDeleted)
            .Select(x => new TeachingClassStudentDto
            {
                StudentId = x.Student.Id,
                FirstName = x.Student.FirstName,
                LastName = x.Student.LastName,
                StudentCode = x.Student.StudentCode,
                NationalCode = x.Student.NationalCode
            })
            .ToList();
        return ServiceResult<IReadOnlyList<TeachingClassStudentDto>>.Success(students);
    }
}
