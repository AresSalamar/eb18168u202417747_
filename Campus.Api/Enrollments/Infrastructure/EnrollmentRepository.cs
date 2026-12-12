using Campus.Api.Enrollments.Application;
using Campus.Api.Enrollments.Domain;
using Campus.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Campus.Api.Enrollments.Infrastructure;

public class EnrollmentRepository(CampusDbContext db) : IEnrollmentRepository
{
    public async Task<bool> TrySaveAsync(Enrollment enrollment, CancellationToken ct)
    {
        db.Add(enrollment);
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            // El índice único también protege ante dos solicitudes simultáneas.
            if (await db.Set<Enrollment>().AnyAsync(e =>
                e.CourseId == enrollment.CourseId && e.StudentCode == enrollment.StudentCode, ct))
                return false;
            throw;
        }
    }
}
