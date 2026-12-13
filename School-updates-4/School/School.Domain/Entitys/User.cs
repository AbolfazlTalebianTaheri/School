using School.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Entitys
{
    public class User : BaseClass<ushort>
    {
        public string? UserName { get; private set; }
        public string? PassWordHash { get; private set; }
        public ushort? StudentId { get; private set; }
        public List<Student> Students { get; private set; } = new();
        public List<TeachingClass> TeachingClasses { get; private set; } = new();
        public UserRole UserRole { get; private set; }
        private User() { }
        public User(string? userName, UserRole userRole, string? passWord, ushort? studentId = null)
        {
            UserName = userName;
            UserRole = userRole;
            PassWordHash = passWord;
            StudentId = studentId;
        }
        public void AddStudent(Student student) =>
            Students.Add(student);
        public void AddTeachingClass(TeachingClass teachingClass)
        {
            if (UserRole != UserRole.Teacher)
                throw new School.Domain.Exceptions.NotATeacherException(
                    "فقط معلم می‌تواند کلاس درسی داشته باشد.");

            if (!TeachingClasses.Contains(teachingClass))
                TeachingClasses.Add(teachingClass);
        }
    }
}
