using TollFeeCalculator;
using TollFeeCalculator.Abstractions;
using TollFeeCalculator.Internal;
#pragma warning disable CA1050
#pragma warning disable IDE0130
public class TollCalculator
{
    private const int MaxDailyFee = 60;
    private readonly FeeTimeTable _feeTimeTable;
    private readonly ITollCalender _tollCalender;
    private readonly ITollFreeVehicleLookup _tollFreeVehicleLookup;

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

        _tollCalender = new DefaultTollCalender();
        _tollFreeVehicleLookup = new DefaultTollFreeVehicleLookup();
    }

    public TollCalculator(
        FeeTimeTable feeTimeTable,
        ITollCalender tollCalender,
        ITollFreeVehicleLookup tollFreeVehicleLookup)
    {
        _feeTimeTable = feeTimeTable;
        _tollCalender = tollCalender;
        _tollFreeVehicleLookup = tollFreeVehicleLookup;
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

        return !_tollCalender.IsTollFreeDate(date) &&
               !_tollFreeVehicleLookup.IsTollFreeVehicle(vehicle) &&
               _feeTimeTable.TryGetFee(TimeOnly.FromDateTime(date), out var fee) ?
            fee :
            0;
    }
}