namespace TollFeeCalculator.Abstractions;

public interface ITollCalender
{
    public bool IsTollFreeDate(DateTime date);
}