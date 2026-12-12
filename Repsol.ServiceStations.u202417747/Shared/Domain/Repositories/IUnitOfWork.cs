namespace Repsol.ServiceStations.u202417747.Shared.Domain.Repositories;

public interface IUnitOfWork
{
    Task CompleteAsync(CancellationToken cancellationToken);
}
