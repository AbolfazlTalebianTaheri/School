using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using School.Domain.Entitys;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Infrastructure.Persistencies.EfCore.PostgerSql.Configurations
{
    public class ClassEnrollmentConfiguration : IEntityTypeConfiguration<ClassEnrollment>
    {
        public void Configure(EntityTypeBuilder<ClassEnrollment> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.Student)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.TeachingClass)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.TeachingClassId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new
            {
                x.StudentId,
                x.TeachingClassId
            })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");
        }
    }
}
