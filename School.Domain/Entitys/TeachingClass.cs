using School.Domain.Enums;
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

            if (teacher.UserRole != UserRole.Teacher)
                throw new InvalidOperationException(
                    "Only teachers can have teaching classes.");

            ClassName = className;
            Teacher = teacher;
            Lesson = lesson;
        }
        public void AddStudent(Student student)
        {
            ArgumentNullException.ThrowIfNull(student);

            if (student.Grade_Level != Lesson.Grade_Level)
                throw new InvalidOperationException(
                    "Student grade does not match lesson grade.");

            if (student.Field_Of_Study != Lesson.Field_Of_Study)
                throw new InvalidOperationException(
                    "Student field of study does not match lesson field.");

            if (_enrollments.Any(x =>
                x.Student == student ||
                (student.Id != default && x.StudentId == student.Id)))
                return;

            _enrollments.Add(new ClassEnrollment(student, this));
        }
    }
}
