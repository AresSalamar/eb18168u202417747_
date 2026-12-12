using Campus.Api.Catalog.Domain;
using Campus.Api.Enrollments.Domain;
using Microsoft.EntityFrameworkCore;

namespace Campus.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder model)
    {
        var courses = model.Entity<Course>();
        courses.ToTable("courses");
        courses.Property(c => c.Id).HasColumnName("id");
        courses.Property(c => c.Name).HasColumnName("name").HasMaxLength(100);
        courses.HasData(new Course(1, "Aplicaciones Web"), new Course(2, "Base de Datos"));

        var enrollments = model.Entity<Enrollment>();
        enrollments.ToTable("enrollments");
        enrollments.Property(e => e.Id).HasColumnName("id");
        enrollments.Property(e => e.CourseId).HasColumnName("course_id");
        enrollments.Property(e => e.StudentCode).HasColumnName("student_code").HasMaxLength(10);
        enrollments.HasIndex(e => new { e.CourseId, e.StudentCode }).IsUnique();
    }
}

