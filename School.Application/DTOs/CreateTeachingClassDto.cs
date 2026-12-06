using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.DTOs
{
    public class CreateTeachingClassDto
    {
            public string ClassName { get; set; } = null!;
            public ushort TeacherId { get; set; }
            public ushort LessonId { get; set; }
    }
}
