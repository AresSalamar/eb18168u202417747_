using Campus.Api.Shared.Domain.Repositories;
using Campus.Api.Enrollments.Application;
using Campus.Api.Enrollments.Domain;
using Campus.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Campus.Api.Enrollments.Infrastructure;

public class EnrollmentRepository(AppDbContext db, IUnitOfWork unitOfWork) : IEnrollmentRepository
{
    public async Task<bool> TrySaveAsync(Enrollment enrollment, CancellationToken ct)
    {
        db.Add(enrollment);
        try
        {
            await unitOfWork.CompleteAsync(ct);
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

