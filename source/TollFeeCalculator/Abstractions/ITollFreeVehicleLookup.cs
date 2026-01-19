namespace TollFeeCalculator.Abstractions;

public interface ITollFreeVehicleLookup
{
    public bool IsTollFreeVehicle(Vehicle vehicle);
}