using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Entitys
{
    public class ClassEnrollment : BaseClass<ushort>
    {
        public ushort StudentId { get; private set; }
        public Student Student { get; private set; } = null!;
        public ushort TeachingClassId { get; private set; }
        public TeachingClass TeachingClass { get; private set; } = null!;
        private ClassEnrollment() { }
        public ClassEnrollment(Student student, TeachingClass teachingClass)
        {
            Student = student;
            TeachingClass = teachingClass;
        }
    }
}
