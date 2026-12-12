using Campus.Api.Catalog.Application;
using Campus.Api.Catalog.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Campus.Api.Catalog.Interfaces.Rest;

public record CourseResource(int Id, string Name);

public static class CourseResourceAssembler
{
    public static CourseResource ToResource(Course course) => new(course.Id, course.Name);
}

[ApiController]
[Route("api/v1/courses")]
public class CoursesController(ICourseQueryService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseResource>>> GetAllCourses(CancellationToken ct)
    {
        var query = new GetAllCoursesQuery();
        var courses = await service.Handle(query, ct);
        return Ok(courses.Select(CourseResourceAssembler.ToResource));
    }
}
