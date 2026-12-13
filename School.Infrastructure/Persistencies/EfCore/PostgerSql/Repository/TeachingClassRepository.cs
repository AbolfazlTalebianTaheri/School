using Microsoft.EntityFrameworkCore;
using School.Application.Repository;
using School.Domain.Entitys;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Infrastructure.Persistencies.EfCore.PostgerSql.Repository
{
    public class TeachingClassRepository(SchoolDbContext dbContext)
     : RepositoryBase<TeachingClass, ushort>(dbContext),
       ITeachingClassRepository
    {
        public async Task<TeachingClass?> GetWithEnrollmentsAsync(ushort id, CancellationToken cancellationToken = default)
        {
            return await _set
                .Include(x => x.Lesson)
                .Include(x => x.Enrollments)
                    .ThenInclude(x => x.Student)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        }

        public async Task<IReadOnlyList<TeachingClass>> GetByTeacherIdAsync(ushort teacherId, CancellationToken cancellationToken = default)
        {
            return await _set
                .AsNoTracking()
                .Include(x => x.Lesson)
                .Include(x => x.Teacher)
                .Include(x => x.Enrollments)
                .Where(x => x.TeacherId == teacherId && !x.IsDeleted)
                .ToListAsync(cancellationToken);
        }
        public async Task<IReadOnlyList<TeachingClass>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
        {
            return await _set
                .AsNoTracking()
                .Include(x => x.Lesson)
                .Include(x => x.Teacher)
                .Include(x => x.Enrollments)
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.ClassName)
                .ToListAsync(cancellationToken);
        }
        public async Task<bool> ExistsAsync(ushort teacherId, ushort lessonId, string className, CancellationToken cancellationToken = default) =>
            await _set.AnyAsync(x => !x.IsDeleted && x.TeacherId == teacherId && x.LessonId == lessonId && x.ClassName == className, cancellationToken);
        public async Task<TeachingClass?> GetWithActiveStudentsAsync(ushort id, CancellationToken cancellationToken = default)
        {
            return await _set
                .AsNoTracking()
                .Where(x => x.Id == id && !x.IsDeleted)
                .Include(x => x.Lesson)
                .Include(x => x.Enrollments.Where(e => !e.IsDeleted))
                    .ThenInclude(e => e.Student)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<TeachingClass?> GetWithEnrollmentsByTeacherAsync(ushort teachingClassId, ushort teacherId, CancellationToken cancellationToken = default) =>
         await _set
                .Include(x => x.Lesson)
                .Include(x => x.Enrollments)
                    .ThenInclude(x => x.Student)
                .FirstOrDefaultAsync(x => x.Id == teachingClassId && x.TeacherId == teacherId && !x.IsDeleted, cancellationToken);
    }
}
