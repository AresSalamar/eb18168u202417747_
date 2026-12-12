using Campus.Api.Enrollments.Domain;

namespace Campus.Api.Enrollments.Application;

public record CreateEnrollmentCommand(int CourseId, string StudentCode);

public interface ICourseLookup
{
    Task<bool> ExistsAsync(int courseId, CancellationToken ct);
}

public interface IEnrollmentRepository
{
    Task<bool> TrySaveAsync(Enrollment enrollment, CancellationToken ct);
}

public interface IEnrollmentCommandService
{
    Task<Enrollment> Handle(CreateEnrollmentCommand command, CancellationToken ct);
}

public class DuplicateEnrollmentException() : Exception("El estudiante ya está matriculado en ese curso.");

public class EnrollmentCommandService(ICourseLookup courses, IEnrollmentRepository repository)
    : IEnrollmentCommandService
{
    public async Task<Enrollment> Handle(CreateEnrollmentCommand command, CancellationToken ct)
    {
        var enrollment = new Enrollment(command.CourseId, command.StudentCode);
        if (!await courses.ExistsAsync(enrollment.CourseId, ct))
            throw new KeyNotFoundException("El curso no existe.");
        if (!await repository.TrySaveAsync(enrollment, ct))
            throw new DuplicateEnrollmentException();
        return enrollment;
    }
}
