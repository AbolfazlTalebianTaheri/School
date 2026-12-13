using School.Domain.Enums;
using School.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Entitys
{
    public class TeachingClass : BaseClass<ushort>
    {
        public string ClassName { get; private set; } = null!;

        public ushort TeacherId { get; private set; }
        public User Teacher { get; private set; } = null!;

        public ushort LessonId { get; private set; }
        public Lesson Lesson { get; private set; } = null!;

        private readonly List<ClassEnrollment> _enrollments = new();
        public IReadOnlyCollection<ClassEnrollment> Enrollments
            => _enrollments.AsReadOnly();

        private TeachingClass() { }

        public TeachingClass(string className, User teacher, Lesson lesson)
        {
            ArgumentNullException.ThrowIfNull(teacher);
            ArgumentNullException.ThrowIfNull(lesson);

            if (string.IsNullOrWhiteSpace(className))
                throw new InvalidTeachingClassException("نام کلاس نمی‌تواند خالی باشد.");

            if (teacher.UserRole != UserRole.Teacher)
                throw new NotATeacherException("فقط معلم می‌تواند کلاس درسی داشته باشد.");

            ClassName = className.Trim();
            Teacher = teacher;
            TeacherId = teacher.Id;
            Lesson = lesson;
            LessonId = lesson.Id;

            teacher.AddTeachingClass(this);
        }

        public void AddStudent(Student student)
        {
            ArgumentNullException.ThrowIfNull(student);

            if (student.Grade_Level != Lesson.Grade_Level ||
                student.Field_Of_Study != Lesson.Field_Of_Study)
                throw new StudentGradeMismatchException(
                    $"دانش‌آموز «{student.FirstName} {student.LastName}» با پایه یا رشته‌ی درس «{Lesson.LessonName}» هماهنگ نیست.");

            var enrollment = _enrollments.FirstOrDefault(x =>
                x.Student == student ||
                (student.Id != default && x.StudentId == student.Id));

            if (enrollment is not null)
            {
                if (enrollment.IsDeleted)
                    enrollment.Restore();

                return;
            }

            _enrollments.Add(new ClassEnrollment(student, this));
        }

        public void AddStudents(IEnumerable<Student> students)
        {
            ArgumentNullException.ThrowIfNull(students);

            foreach (var student in students)
                AddStudent(student);
        }

        public bool RemoveStudent(Student student)
        {
            ArgumentNullException.ThrowIfNull(student);

            var enrollment = _enrollments.FirstOrDefault(x =>
                !x.IsDeleted &&
                (x.Student == student ||
                 (student.Id != default && x.StudentId == student.Id)));

            if (enrollment is null)
                return false;

            enrollment.MarkAsDeleted();
            return true;
        }
    }
}
