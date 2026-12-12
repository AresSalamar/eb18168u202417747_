using System.Data;
using Microsoft.EntityFrameworkCore;
using Repsol.ServiceStations.u202417747.Shared.Domain.Events;
using Repsol.ServiceStations.u202417747.Shared.Domain.Model;
using Repsol.ServiceStations.u202417747.Shared.Domain.Repositories;
using Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence;
using Repsol.ServiceStations.u202417747.Dispensing.Application.ACL;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Commands;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Repositories;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Services;
namespace Repsol.ServiceStations.u202417747.Dispensing.Application.CommandServices;

/// <summary>Coordinates validation, persistence and event publication in a single transaction.</summary>
/// <remarks>Post-exam comparison prepared with ChatGPT for Kevin Salazar Marquina.</remarks>
public sealed class FuelDispenseEventCommandService(IFuelDispenseEventRepository repository,
    IUnitOfWork unitOfWork, ExternalStationsService stations, AppDbContext context) : IFuelDispenseEventCommandService
{
    /// <summary>Creates the dispense and publishes its event atomically.</summary>
    /// <param name="command">The validated creation request.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The stored dispense or a business validation failure.</returns>
    public async Task<Result<FuelDispenseEvent>> Handle(CreateFuelDispenseEventCommand command, CancellationToken cancellationToken)
    {
        FuelDispenseEvent entity;
        try { entity = new FuelDispenseEvent(command); }
        catch (ArgumentException exception) { return Result<FuelDispenseEvent>.Failure(exception.Message); }

        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var error = await stations.CheckAvailabilityAsync(command.PumpStationId, cancellationToken);
        if (error is not null) return Result<FuelDispenseEvent>.Failure(error);
        if (await repository.ExistsByDispenseIdAsync(entity.DispenseId, cancellationToken))
            return Result<FuelDispenseEvent>.Failure("Dispense already exists");

        await repository.AddAsync(entity, cancellationToken);
        await stations.NotifyAsync(new DispenseStartedEvent(entity.PumpStationId, entity.DispenseId, entity.StartedAt), cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Result<FuelDispenseEvent>.Success(entity);
    }
}
