namespace TollFeeCalculator;

public class FeeTimeTable
{
    private readonly List<FeeTimeTableItem> _fees = [];

    public FeeTimeTable WithFee(TimeOnly start, TimeOnly end, int amount)
    {
        var overlapping = _fees.FirstOrDefault(fee => start < fee.End && fee.Start < end);
        if (overlapping is not null)
        {
            throw new InvalidOperationException(
                $"Fee [{start:T} - {end:T}] overlaps with existing fee [{overlapping.Start:T} - {overlapping.End:T}]");
        }

        _fees.Add(new FeeTimeTableItem(start, end, amount));
        return this;
    }

    public bool TryGetFee(TimeOnly time, out int fee)
    {
        var timeTableFee = _fees.FirstOrDefault(fee => fee.Start <= time && fee.End > time);
        fee = timeTableFee?.Amount ?? 0;
        return timeTableFee is not null;
    }

    private record FeeTimeTableItem(
        TimeOnly Start,
        TimeOnly End,
        int Amount
    );
}