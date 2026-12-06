using School.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.DTOs
{
    public class TeachingClassDto
    {
        public ushort Id { get; set; }
        public string ClassName { get; set; } = null!;
        public string LessonName { get; set; } = null!;
        public Grade_Level Grade_Level { get; set; }
        public Field_Of_Study Field_Of_Study { get; set; }
    }
}
