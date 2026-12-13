using School.Domain.Entitys;
using School.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.Repository
{
    public interface IStudentRepository : IRepository<Student, ushort>
    {
        Task<IReadOnlyList<Student>> GetByGradeAndFieldAsync(Grade_Level grade, Field_Of_Study field, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Student>> GetByStudentCodesAsync(IReadOnlyCollection<int> studentCodes, CancellationToken cancellationToken = default);
    }
}
