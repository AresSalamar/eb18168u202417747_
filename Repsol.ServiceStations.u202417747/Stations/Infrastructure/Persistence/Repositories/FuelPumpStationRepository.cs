using Microsoft.EntityFrameworkCore;
using Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202417747.Stations.Domain.Repositories;
namespace Repsol.ServiceStations.u202417747.Stations.Infrastructure.Persistence.Repositories;

public sealed class FuelPumpStationRepository(AppDbContext context) : IFuelPumpStationRepository
{
    public async Task<IReadOnlyList<FuelPumpStation>> ListAsync(CancellationToken cancellationToken) =>
        await context.FuelPumpStations.AsNoTracking().OrderBy(x => x.Id).ToListAsync(cancellationToken);

    public Task<FuelPumpStation?> FindByIdAsync(int id, CancellationToken cancellationToken) =>
        context.FuelPumpStations.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
}
