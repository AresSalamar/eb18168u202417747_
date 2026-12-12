using Campus.Api.Catalog.Interfaces;
using Campus.Api.Enrollments.Application;

namespace Campus.Api.Enrollments.Infrastructure;

public class CatalogAdapter(ICatalogFacade catalog) : ICourseLookup
{
    public Task<bool> ExistsAsync(int courseId, CancellationToken ct)
        => catalog.CourseExistsAsync(courseId, ct);
}
