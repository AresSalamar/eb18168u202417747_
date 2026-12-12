using Campus.Api.Catalog.Domain;

namespace Campus.Api.Catalog.Application;

public record GetAllCoursesQuery;

public interface ICourseRepository
{
    Task<List<Course>> ListAsync(CancellationToken ct);
    Task<bool> ExistsAsync(int id, CancellationToken ct);
}

public interface ICourseQueryService
{
    Task<List<Course>> Handle(GetAllCoursesQuery query, CancellationToken ct);
}

public class CourseQueryService(ICourseRepository repository) : ICourseQueryService
{
    public Task<List<Course>> Handle(GetAllCoursesQuery query, CancellationToken ct)
        => repository.ListAsync(ct);
}
