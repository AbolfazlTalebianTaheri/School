using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.DTOs
{
    public class AddStudentToClassDto
    {
            public ushort TeachingClassId { get; set; }
            public ushort StudentId { get; set; }
    }
}
