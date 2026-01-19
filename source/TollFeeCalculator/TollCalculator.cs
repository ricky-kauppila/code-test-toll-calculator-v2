using TollFeeCalculator;

#pragma warning disable IDE0130

public class TollCalculator
{
    private readonly FeeTimeTable _feeTimeTable;

    public TollCalculator()
    {
        _feeTimeTable = new FeeTimeTable()
            .WithFee(new TimeOnly(06, 00), new TimeOnly(06, 30), 8)
            .WithFee(new TimeOnly(06, 30), new TimeOnly(07, 00), 13)
            .WithFee(new TimeOnly(07, 00), new TimeOnly(08, 00), 18)
            .WithFee(new TimeOnly(08, 00), new TimeOnly(08, 30), 13)
            .WithFee(new TimeOnly(08, 30), new TimeOnly(15, 00), 8)
            .WithFee(new TimeOnly(15, 00), new TimeOnly(15, 30), 13)
            .WithFee(new TimeOnly(15, 30), new TimeOnly(17, 00), 18)
            .WithFee(new TimeOnly(17, 00), new TimeOnly(18, 00), 13)
            .WithFee(new TimeOnly(18, 00), new TimeOnly(18, 30), 8);
    }

    ///Calculate the total toll fee for one day
    /// <param name="vehicle">the vehicle</param>
    /// <param name="dates">date and time of all passes on one day</param>
    /// <returns>the total toll fee for that day</returns>
    public int GetTollFee(Vehicle? vehicle, DateTime[] dates)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        if (dates.Length == 0)
        {
            return 0;
        }

        var tollIntervals = new List<TollInterval>();
        foreach (var dateTime in dates.OrderBy(d => d))
        {
            var tollFee = GetTollFee(dateTime, vehicle);
            if (tollFee == 0)
            {
                continue;
            }

            if (tollIntervals.Count == 0)
            {
                tollIntervals.Add(TollInterval.OneHour(dateTime));
            }

            var interval = tollIntervals[^1];
            if (!interval.IsInInterval(dateTime))
            {
                interval = TollInterval.OneHour(dateTime);
                tollIntervals.Add(interval);
            }

            interval.UpdateFee(GetTollFee(dateTime, vehicle));
        }

        return Math.Min(60, tollIntervals.Sum(t => t.Fee));
    }

    public int GetTollFee(DateTime date, Vehicle? vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);

        if (IsTollFreeDate(date) || IsTollFreeVehicle(vehicle))
        {
            return 0;
        }

        return _feeTimeTable.TryGetFee(TimeOnly.FromDateTime(date), out var fee) ? 
            fee : 
            0;
    }

    private static bool IsTollFreeVehicle(Vehicle vehicle)
    {
        var vehicleType = vehicle.GetVehicleType();
        return vehicleType.Equals(nameof(TollFreeVehicles.Motorbike)) ||
               vehicleType.Equals(nameof(TollFreeVehicles.Tractor)) ||
               vehicleType.Equals(nameof(TollFreeVehicles.Emergency)) ||
               vehicleType.Equals(nameof(TollFreeVehicles.Diplomat)) ||
               vehicleType.Equals(nameof(TollFreeVehicles.Foreign)) ||
               vehicleType.Equals(nameof(TollFreeVehicles.Military));
    }

    private static bool IsTollFreeDate(DateTime date)
    {
        var year = date.Year;
        var month = date.Month;
        var day = date.Day;

        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            return true;
        }

        if (year == 2013)
        {
            if ((month == 1 && day == 1) ||
                (month == 3 && day is 28 or 29) ||
                (month == 4 && day is 1 or 30) ||
                (month == 5 && day is 1 or 8 or 9) ||
                (month == 6 && day is 5 or 6 or 21) ||
                month == 7 ||
                (month == 11 && day == 1) ||
                (month == 12 && day is 24 or 25 or 26 or 31))
            {
                return true;
            }
        }

        return false;
    }

    private enum TollFreeVehicles
    {
        Motorbike = 0,
        Tractor = 1,
        Emergency = 2,
        Diplomat = 3,
        Foreign = 4,
        Military = 5
    }
}