using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using School.Domain.Entitys;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Infrastructure.Persistencies.EfCore.PostgerSql.Configurations
{
    public class TeachingClassConfiguration : IEntityTypeConfiguration<TeachingClass>
    {
        public void Configure(EntityTypeBuilder<TeachingClass> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Teacher)
                .WithMany(x => x.TeachingClasses)
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Lesson)
                .WithMany(x => x.TeachingClasses)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ClassName)
                .IsRequired()
                .HasMaxLength(100);
            // Teacher Relationship
            builder.HasOne(x => x.Teacher)
                .WithMany(x => x.TeachingClasses)
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
            // Lesson Relationship
            builder.HasOne(x => x.Lesson)
                .WithMany(x => x.TeachingClasses)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Restrict);
            // Enrollment Relationship
            builder.HasMany(x => x.Enrollments)
                .WithOne(x => x.TeachingClass)
                .HasForeignKey(x => x.TeachingClassId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
