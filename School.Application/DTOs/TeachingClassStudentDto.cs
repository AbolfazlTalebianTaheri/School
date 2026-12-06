using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.DTOs
{
    public class TeachingClassStudentDto
    {
        public ushort StudentId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int StudentCode { get; set; }
        public string NationalCode { get; set; } = null!;
    }
}
