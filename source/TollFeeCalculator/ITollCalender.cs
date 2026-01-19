namespace TollFeeCalculator;

public interface ITollCalender
{
    public bool IsTollFreeDate(DateTime date);
}