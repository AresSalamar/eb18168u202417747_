using Campus.Api.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace Campus.Api.Persistence;

public class CampusDbContext(DbContextOptions<CampusDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder model)
    {
        var courses = model.Entity<Course>();
        courses.ToTable("courses");
        courses.Property(c => c.Id).HasColumnName("id");
        courses.Property(c => c.Name).HasColumnName("name").HasMaxLength(100);
        courses.HasData(new Course(1, "Aplicaciones Web"), new Course(2, "Base de Datos"));

    }
}
