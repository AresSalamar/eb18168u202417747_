using Repsol.ServiceStations.u202417747.Shared.Domain.Repositories;
using Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence;
namespace Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence.Repositories;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task CompleteAsync(CancellationToken cancellationToken) =>
        await context.SaveChangesAsync(cancellationToken);
}
