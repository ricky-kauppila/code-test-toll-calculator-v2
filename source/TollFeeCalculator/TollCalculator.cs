using TollFeeCalculator;

#pragma warning disable IDE0130

public class TollCalculator
{
    private const int MaxDailyFee = 60;
    private readonly ITollCalender _tollCalender;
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

        _tollCalender = new TollCalender();
    }

    public TollCalculator(FeeTimeTable feeTimeTable, ITollCalender tollCalender)
    {
        _feeTimeTable = feeTimeTable;
        _tollCalender = tollCalender;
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

        var tollFees = new TollIntervalAggregator();
        foreach (var dateTime in dates)
        {
            tollFees.RegisterTollPassing(
                dateTime, 
                GetTollFee(dateTime, vehicle)
            );
        }

        var totalFee = tollFees
            .AggregateHourly()
            .Sum(f => f.Fee);
        
        return Math.Min(MaxDailyFee, totalFee);
    }

    public int GetTollFee(DateTime date, Vehicle? vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        if (_tollCalender.IsTollFreeDate(date) || IsTollFreeVehicle(vehicle))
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