using Campus.Api.Catalog.Application;

namespace Campus.Api.Catalog.Interfaces;

public interface ICatalogFacade
{
    Task<bool> CourseExistsAsync(int id, CancellationToken ct);
}

// Contrato interno entre contextos. No agrega otra ruta HTTP.
public class CatalogFacade(ICourseRepository repository) : ICatalogFacade
{
    public Task<bool> CourseExistsAsync(int id, CancellationToken ct)
        => repository.ExistsAsync(id, ct);
}
