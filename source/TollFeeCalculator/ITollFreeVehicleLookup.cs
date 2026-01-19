namespace TollFeeCalculator;

public interface ITollFreeVehicleLookup
{
    public bool IsTollFreeVehicle(Vehicle vehicle);
}