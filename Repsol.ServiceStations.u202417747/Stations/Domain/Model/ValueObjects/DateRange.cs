namespace Repsol.ServiceStations.u202417747.Stations.Domain.Model.ValueObjects;

/// <summary>Represents an inclusive calibration date interval.</summary>
/// <remarks>Post-exam comparison prepared with ChatGPT for Kevin Salazar Marquina.</remarks>
public sealed record DateRange
{
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }

    private DateRange() { }

    public DateRange(DateOnly startDate, DateOnly endDate)
    {
        if (startDate > endDate) throw new ArgumentException("Invalid calibration window");
        StartDate = startDate;
        EndDate = endDate;
    }

    public bool Contains(DateOnly date) => StartDate <= date && date <= EndDate;
}
