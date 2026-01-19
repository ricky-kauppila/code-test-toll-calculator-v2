namespace TollFeeCalculator.Internal;

internal class TollIntervalAggregator
{
    private readonly List<TollFeeRegistration> _registrations = [];

    public void RegisterTollPassing(DateTime dateTime, int fee)
    {
        _registrations.Add(new TollFeeRegistration(dateTime, fee));
    }

    public IReadOnlyCollection<TollInterval> AggregateHourly()
    {
        var intervals = new List<TollInterval>();

        foreach (var registration in _registrations.OrderBy(r => r.DateTime))
        {
            var lastInterval = intervals.LastOrDefault();
            if (lastInterval != null && lastInterval.IsInInterval(registration.DateTime))
            {
                lastInterval.UpdateFee(registration.Fee);
                continue;
            }

            var newInterval = TollInterval.OneHourFrom(
                registration.DateTime, 
                registration.Fee
            );
            
            intervals.Add(newInterval);
        }

        return intervals;
    }

    private record struct TollFeeRegistration(
        DateTime DateTime,
        int Fee
    );
}