using Microsoft.EntityFrameworkCore;
using Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence.Configuration;
using Repsol.ServiceStations.u202417747.Shared.Domain.Model;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Aggregates;
namespace Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence;

/// <summary>Maps the Repsol aggregates and maintains internal audit timestamps.</summary>
/// <remarks>Post-exam comparison prepared with ChatGPT for Kevin Salazar Marquina.</remarks>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<FuelPumpStation> FuelPumpStations => Set<FuelPumpStation>();
    public DbSet<FuelDispenseEvent> FuelDispenseEvents => Set<FuelDispenseEvent>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<FuelPumpStation>(entity =>
        {
            entity.ToTable("fuel_pump_stations");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.SerialCode).HasColumnName("serial_code").HasMaxLength(24).IsRequired();
            entity.Property(x => x.NozzleStandard).HasColumnName("nozzle_standard").HasMaxLength(20).IsRequired();
            entity.Property(x => x.ActiveDispenseId).HasColumnName("active_dispense_id").IsConcurrencyToken();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.Ignore(x => x.AvailabilityState);
            entity.OwnsOne(x => x.CalibrationWindow, owned =>
            {
                owned.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date");
                owned.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date");
            });
            entity.Navigation(x => x.CalibrationWindow).IsRequired();
        });
        builder.Entity<FuelDispenseEvent>(entity =>
        {
            entity.ToTable("fuel_dispense_events");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.DispenseId).HasColumnName("dispense_id");
            entity.HasIndex(x => x.DispenseId).IsUnique();
            entity.Property(x => x.PumpStationId).HasColumnName("pump_station_id");
            entity.Property(x => x.VolumeInLiters).HasColumnName("volume_in_liters").HasPrecision(18, 4);
            entity.Property(x => x.UnitPricePerLiter).HasColumnName("unit_price_per_liter").HasPrecision(18, 4);
            entity.Property(x => x.AttendantCode).HasColumnName("attendant_code").HasMaxLength(16).IsRequired();
            entity.Property(x => x.DispenseStatus).HasColumnName("dispense_status").HasConversion<string>().HasMaxLength(20);
            entity.Property(x => x.StartedAt).HasColumnName("started_at");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.Ignore(x => x.TotalAmountCharged);
        });
        builder.UsePhysicalNaming();
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Entity.SetAudit(entry.State == EntityState.Added);
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}
