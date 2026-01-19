using TollFeeCalculator;
#pragma warning disable IDE0130

public class TollCalculator
{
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

        if (IsTollFreeDate(date) || IsTollFreeVehicle(vehicle)) return 0;

        int hour = date.Hour;
        int minute = date.Minute;

        if (hour == 6 && minute >= 0 && minute <= 29) return 8;
        else if (hour == 6 && minute >= 30 && minute <= 59) return 13;
        else if (hour == 7 && minute >= 0 && minute <= 59) return 18;
        else if (hour == 8 && minute >= 0 && minute <= 29) return 13;
        else if (hour >= 8 && hour <= 14 && minute >= 30 && minute <= 59) return 8;
        else if (hour == 15 && minute >= 0 && minute <= 29) return 13;
        else if (hour == 15 && minute >= 0 || hour == 16 && minute <= 59) return 18;
        else if (hour == 17 && minute >= 0 && minute <= 59) return 13;
        else if (hour == 18 && minute >= 0 && minute <= 29) return 8;
        else return 0;
    }

    private bool IsTollFreeVehicle(Vehicle vehicle)
    {
        String vehicleType = vehicle.GetVehicleType();
        return vehicleType.Equals(TollFreeVehicles.Motorbike.ToString()) ||
               vehicleType.Equals(TollFreeVehicles.Tractor.ToString()) ||
               vehicleType.Equals(TollFreeVehicles.Emergency.ToString()) ||
               vehicleType.Equals(TollFreeVehicles.Diplomat.ToString()) ||
               vehicleType.Equals(TollFreeVehicles.Foreign.ToString()) ||
               vehicleType.Equals(TollFreeVehicles.Military.ToString());
    }

    private Boolean IsTollFreeDate(DateTime date)
    {
        int year = date.Year;
        int month = date.Month;
        int day = date.Day;

        if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday) return true;

        if (year == 2013)
        {
            if (month == 1 && day == 1 ||
                month == 3 && (day == 28 || day == 29) ||
                month == 4 && (day == 1 || day == 30) ||
                month == 5 && (day == 1 || day == 8 || day == 9) ||
                month == 6 && (day == 5 || day == 6 || day == 21) ||
                month == 7 ||
                month == 11 && day == 1 ||
                month == 12 && (day == 24 || day == 25 || day == 26 || day == 31))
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