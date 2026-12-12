using Campus.Api.Catalog.Application;
using Campus.Api.Catalog.Domain;
using Campus.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Campus.Api.Catalog.Infrastructure;

public class CourseRepository(AppDbContext db) : ICourseRepository
{
    public Task<List<Course>> ListAsync(CancellationToken ct)
        => db.Set<Course>().AsNoTracking().OrderBy(c => c.Id).ToListAsync(ct);

    public Task<bool> ExistsAsync(int id, CancellationToken ct)
        => db.Set<Course>().AnyAsync(c => c.Id == id, ct);
}

