using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using School.Domain.Entitys;

namespace School.Infrastructure.Persistencies.EfCore.PostgerSql.Configurations
{
    public class ClassAttendanceConfiguration : IEntityTypeConfiguration<ClassAttendance>
    {
        public void Configure(EntityTypeBuilder<ClassAttendance> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Date).IsRequired();
            builder.Property(x => x.Status).IsRequired();

            builder.HasOne(x => x.TeachingClass)
                .WithMany()
                .HasForeignKey(x => x.TeachingClassId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // هر دانش‌آموز در هر کلاس و هر تاریخ فقط یک رکورد دارد
            builder.HasIndex(x => new { x.TeachingClassId, x.StudentId, x.Date })
                .IsUnique()
                .HasFilter("\"IsDeleted\" = false");
        }
    }
}
