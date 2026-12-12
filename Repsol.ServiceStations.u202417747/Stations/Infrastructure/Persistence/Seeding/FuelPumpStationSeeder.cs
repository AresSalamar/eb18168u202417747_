using Microsoft.EntityFrameworkCore;
using Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.ValueObjects;
namespace Repsol.ServiceStations.u202417747.Stations.Infrastructure.Persistence.Seeding;

public static class FuelPumpStationSeeder
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        var stations = new[]
        {
            new FuelPumpStation(1, "RP-LIMA-0101", "Euro5 Diesel HV", new DateRange(new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31))),
            new FuelPumpStation(2, "RP-LIMA-0102", "Regular 90 Std", new DateRange(new DateOnly(2026, 1, 1), new DateOnly(2028, 6, 15))),
            new FuelPumpStation(3, "RP-LIMA-0103", "Premium 97 Max", new DateRange(new DateOnly(2026, 2, 1), new DateOnly(2027, 2, 1))),
            new FuelPumpStation(4, "RP-LIMA-0104", "GLP Autogas Pro", new DateRange(new DateOnly(2026, 3, 15), new DateOnly(2029, 3, 15))),
            new FuelPumpStation(5, "RP-LIMA-0105", "GNV FastFill V2", new DateRange(new DateOnly(2026, 5, 10), new DateOnly(2030, 5, 10)))
        };
        foreach (var station in stations)
            if (!await context.FuelPumpStations.AnyAsync(x => x.Id == station.Id, cancellationToken))
                context.FuelPumpStations.Add(station);
        await context.SaveChangesAsync(cancellationToken);
    }
}
