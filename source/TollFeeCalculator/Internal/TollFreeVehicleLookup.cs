using TollFeeCalculator.Abstractions;

namespace TollFeeCalculator.Internal;

internal class DefaultTollFreeVehicleLookup : ITollFreeVehicleLookup
{
    public bool IsTollFreeVehicle(Vehicle vehicle)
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