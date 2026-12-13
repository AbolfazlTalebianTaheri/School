using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using School.Domain.Constants;
using School.Domain.Entitys;
namespace School.Infrastructure.Persistencies.EfCore.PostgerSql.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FirstName)
                .HasMaxLength(StudentConstant.MaxLenghFirstName)
                .IsUnicode(true)
                .IsRequired();
            builder.Property(x => x.LastName)
                .HasMaxLength(StudentConstant.MaxLenghLastName)
                .IsUnicode(true)
                .IsRequired();
            builder.Property(x => x.StudentCode)
                .IsRequired();
            builder.Property(x => x.NationalCode)
                .HasMaxLength(10)
                .IsRequired();
            builder.Property(x => x.Grade_Level)
                .IsRequired();
            builder.Property(x => x.Field_Of_Study)
                .IsRequired();
            // Parent - Student (Many-to-Many)
            builder.HasMany(x => x.Users)
                .WithMany(x => x.Students);
        }
    }
}