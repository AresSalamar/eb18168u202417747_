using Microsoft.EntityFrameworkCore;
using Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Repositories;
namespace Repsol.ServiceStations.u202417747.Dispensing.Infrastructure.Persistence.Repositories;

public sealed class FuelDispenseEventRepository(AppDbContext context) : IFuelDispenseEventRepository
{
    public async Task AddAsync(FuelDispenseEvent entity, CancellationToken cancellationToken) =>
        await context.FuelDispenseEvents.AddAsync(entity, cancellationToken);

    public Task<bool> ExistsByDispenseIdAsync(Guid dispenseId, CancellationToken cancellationToken) =>
        context.FuelDispenseEvents.AnyAsync(x => x.DispenseId == dispenseId, cancellationToken);
}
