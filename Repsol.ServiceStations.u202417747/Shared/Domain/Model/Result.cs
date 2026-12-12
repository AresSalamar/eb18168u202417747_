namespace Repsol.ServiceStations.u202417747.Shared.Domain.Model;

public sealed record Result<T>(T? Value, string? Error) where T : class
{
    public bool IsSuccess => Error is null;
    public static Result<T> Success(T value) => new(value, null);
    public static Result<T> Failure(string error) => new(null, error);
}
