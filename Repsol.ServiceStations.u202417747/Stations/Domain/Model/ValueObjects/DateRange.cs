namespace Repsol.ServiceStations.u202417747.Stations.Domain.Model.ValueObjects;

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
