using Campus.Api.Enrollments.Application;
using Campus.Api.Enrollments.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Campus.Api.Enrollments.Interfaces.Rest;

public record CreateEnrollmentResource(int CourseId, string StudentCode);
public record EnrollmentResource(int Id, int CourseId, string StudentCode);

public static class EnrollmentAssembler
{
    public static CreateEnrollmentCommand ToCommand(CreateEnrollmentResource input)
        => new(input.CourseId, input.StudentCode);

    public static EnrollmentResource ToResource(Enrollment entity)
        => new(entity.Id, entity.CourseId, entity.StudentCode);
}

[ApiController]
[Route("api/v1/enrollments")]
public class EnrollmentsController(IEnrollmentCommandService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<EnrollmentResource>(201)]
    [ProducesResponseType<ProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> Create([FromBody] CreateEnrollmentResource resource, CancellationToken ct)
    {
        try
        {
            var command = EnrollmentAssembler.ToCommand(resource);
            var enrollment = await service.Handle(command, ct);
            return StatusCode(201, EnrollmentAssembler.ToResource(enrollment));
        }
        catch (ArgumentException ex) { return Problem(statusCode: 400, detail: ex.Message); }
        catch (KeyNotFoundException ex) { return Problem(statusCode: 404, detail: ex.Message); }
        catch (DuplicateEnrollmentException ex) { return Problem(statusCode: 409, detail: ex.Message); }
    }
}
