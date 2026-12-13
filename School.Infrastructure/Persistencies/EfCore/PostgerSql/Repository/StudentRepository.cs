using Microsoft.EntityFrameworkCore;
using School.Application.Repository;
using School.Domain.Entitys;
using School.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Infrastructure.Persistencies.EfCore.PostgerSql.Repository
{
    public class StudentRepository(SchoolDbContext dbContext) : RepositoryBase<Student, ushort>(dbContext), IStudentRepository
    {
        public async Task<IReadOnlyList<Student>> GetByStudentCodesAsync(IReadOnlyCollection<int> studentCodes, CancellationToken cancellationToken = default)
        {
            return await _set.Where(x => !x.IsDeleted && studentCodes.Contains(x.StudentCode))
                .ToListAsync(cancellationToken);
        }
        public async Task<IReadOnlyList<Student>> GetByGradeAndFieldAsync(Grade_Level grade, Field_Of_Study field, CancellationToken cancellationToken = default)
        {
            return await _set.Where(x => !x.IsDeleted && x.Grade_Level == grade && x.Field_Of_Study == field)
                .ToListAsync(cancellationToken);
        }
    }
}
