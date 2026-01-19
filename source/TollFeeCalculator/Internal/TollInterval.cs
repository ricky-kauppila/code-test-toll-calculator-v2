namespace TollFeeCalculator.Internal;

internal class TollInterval
{
    /// <param name="start">Inclusive point in time when interval starts</param>
    /// <param name="end">Exclusive point in time when interval ends</param>
    /// <param name="fee"></param>
    public TollInterval(DateTime start, DateTime end, int fee)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(start, end);
        Start = start;
        End = end;
        Fee = fee;
    }

    public DateTime Start { get; }
    public DateTime End { get; }
    public int Fee { get; private set; }

    public bool IsInInterval(DateTime date)
    {
        return date >= Start && date < End;
    }

    public void UpdateFee(int value)
    {
        if (value > Fee)
        {
            Fee = value;
        }
    }

    public static TollInterval OneHourFrom(DateTime start, int fee)
    {
        return new TollInterval(start, start.AddHours(1), fee);
    }
}