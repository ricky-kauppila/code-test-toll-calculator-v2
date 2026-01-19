namespace TollFeeCalculator.Tests;

[TestClass]
public sealed class TollCalculatorTests
{
    private readonly TollCalculator _calculator = new();

    [TestMethod]
    public void GetTollFee_GivenNoPasses_ReturnsZeroTollFee()
    {
        // Arrange & Act
        var actual = _calculator.GetTollFee(TestVehicle.TolledVehicle, []);

        // Assert
        Assert.AreEqual(0, actual);
    }

    [TestMethod]
    public void GetTollFee_GivenNullVehicle_Throws()
    {
        // Arrange
        var pass = DateTime.Parse("2013-01-02 06:00");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _calculator.GetTollFee(pass, null));
        Assert.Throws<ArgumentNullException>(() => _calculator.GetTollFee(null, [pass]));
    }

    [TestMethod]
    [DynamicData(nameof(TollFreeDates))]
    public void GetTollFee_GivenPassesDuringTollFreeDate_ReturnsZeroTollFee(DateTime dateTime)
    {
        // Arrange & Act
        var actual = _calculator.GetTollFee(TestVehicle.TolledVehicle, [dateTime]);

        // Assert
        Assert.AreEqual(0, actual);
    }

    [TestMethod]
    [DynamicData(nameof(TollFreeDates))]
    public void GetTollFee_GivenPassDuringTollFreeDate_ReturnsZeroTollFee(DateTime dateTime)
    {
        // Arrange & Act
        var actual = _calculator.GetTollFee(dateTime, TestVehicle.TolledVehicle);

        // Assert
        Assert.AreEqual(0, actual);
    }

    [TestMethod]
    [DynamicData(nameof(TollFreeVehicles))]
    public void GetTollFee_GivenPassesWithTollFreeVehicleDuringTollableDate_ReturnsZeroTollFee(Vehicle vehicle)
    {
        // Arrange & Act
        var actual = _calculator.GetTollFee(DateTime.Parse("2013-01-02 06:00"), vehicle);

        // Assert
        Assert.AreEqual(0, actual);
    }

    [TestMethod]
    [DynamicData(nameof(SingleTollPassAndExpectedAmount))]
    public void GetTollFee_GivenPassesDuringTollableDate_ReturnsExpectedTollFee(DateTime dateTime,
        int expectedAmount)
    {
        // Arrange & Act
        var actual = _calculator.GetTollFee(dateTime, TestVehicle.TolledVehicle);


        // Assert
        Assert.AreEqual(expectedAmount, actual);
    }

    [TestMethod]
    [DynamicData(nameof(MultipleTollPassesWithinAnHourAndExpectedAmount))]
    public void GetTollFee_GivenMultiplePassesWithinAnHour_ReturnsExpectedTollFee(DateTime[] dateTimes,
        int expectedAmount)
    {
        // Arrange & Act
        var actual = _calculator.GetTollFee(TestVehicle.TolledVehicle, dateTimes);

        // Assert
        Assert.AreEqual(expectedAmount, actual);
    }

    [TestMethod]
    [DynamicData(nameof(MultipleTollPassesSpanningMultipleHoursAndExpectedAmount))]
    public void GetTollFee_GivenMultiplePassesSpanningMultipleHours_ReturnsExpectedAggregatedTollFee(DateTime[] dateTimes,
        int expectedAmount)
    {
        // Arrange & Act
        var actual = _calculator.GetTollFee(TestVehicle.TolledVehicle, dateTimes);
        // Assert
        Assert.AreEqual(expectedAmount, actual);
    }

    [TestMethod]
    public void GetTollFee_GivenMultiplePassesExceedingDailyMaximum_ReturnsCappedTollFee()
    {
        // Arrange
        var passes = new[]
        {
            DateTime.Parse("2013-01-02 06:00"),
            DateTime.Parse("2013-01-02 07:01"),
            DateTime.Parse("2013-01-02 08:02"),
            DateTime.Parse("2013-01-02 09:03"),
            DateTime.Parse("2013-01-02 10:04"),
            DateTime.Parse("2013-01-02 11:05"),
            DateTime.Parse("2013-01-02 12:06"),
            DateTime.Parse("2013-01-02 13:07"),
            DateTime.Parse("2013-01-02 14:08"),
            DateTime.Parse("2013-01-02 15:09"),
            DateTime.Parse("2013-01-02 16:10"),
            DateTime.Parse("2013-01-02 17:11"),
        };

        // Act
        var actual = _calculator.GetTollFee(TestVehicle.TolledVehicle, passes);

        // Assert
        Assert.AreEqual(60, actual);
    }

    public static IEnumerable<DateTime> TollFreeDates()
    {
        yield return DateTime.Parse("2026-01-17 08:00"); // Saturday
        yield return DateTime.Parse("2026-01-18 08:00"); // Sunday

        // Public Holidays and days before
        yield return DateTime.Parse("2013-01-01 08:00");
        yield return DateTime.Parse("2013-03-28 08:00");
        yield return DateTime.Parse("2013-03-29 08:00");
        yield return DateTime.Parse("2013-04-01 08:00");
        yield return DateTime.Parse("2013-04-30 08:00");
        yield return DateTime.Parse("2013-05-01 08:00");
        yield return DateTime.Parse("2013-05-08 08:00");
        yield return DateTime.Parse("2013-05-09 08:00");
        yield return DateTime.Parse("2013-06-05 08:00");
        yield return DateTime.Parse("2013-06-06 08:00");
        yield return DateTime.Parse("2013-06-21 08:00");
        yield return DateTime.Parse("2013-07-10 08:00");
        yield return DateTime.Parse("2013-11-01 08:00");
        yield return DateTime.Parse("2013-12-24 08:00");
        yield return DateTime.Parse("2013-12-25 08:00");
        yield return DateTime.Parse("2013-12-26 08:00");
        yield return DateTime.Parse("2013-12-31 08:00");
    }

    public static IEnumerable<Vehicle> TollFreeVehicles()
    {
        yield return new TestVehicle("Motorbike");
        yield return new TestVehicle("Tractor");
        yield return new TestVehicle("Emergency");
        yield return new TestVehicle("Diplomat");
        yield return new TestVehicle("Foreign");
        yield return new TestVehicle("Military");
    }

    public static IEnumerable<object?[]> SingleTollPassAndExpectedAmount()
    {
        yield return [DateTime.Parse("2013-01-02 05:59"), 0];

        yield return [DateTime.Parse("2013-01-02 06:00"), 8];
        yield return [DateTime.Parse("2013-01-02 06:29"), 8];

        yield return [DateTime.Parse("2013-01-02 06:30"), 13];
        yield return [DateTime.Parse("2013-01-02 06:59"), 13];

        yield return [DateTime.Parse("2013-01-02 07:00"), 18];
        yield return [DateTime.Parse("2013-01-02 07:59"), 18];

        yield return [DateTime.Parse("2013-01-02 08:00"), 13];
        yield return [DateTime.Parse("2013-01-02 08:29"), 13];

        yield return [DateTime.Parse("2013-01-02 08:30"), 8];
        yield return [DateTime.Parse("2013-01-02 14:59"), 8];

        yield return [DateTime.Parse("2013-01-02 15:00"), 13];
        yield return [DateTime.Parse("2013-01-02 15:29"), 13];

        yield return [DateTime.Parse("2013-01-02 15:30"), 18];
        yield return [DateTime.Parse("2013-01-02 16:59"), 18];

        yield return [DateTime.Parse("2013-01-02 17:00"), 13];
        yield return [DateTime.Parse("2013-01-02 17:59"), 13];

        yield return [DateTime.Parse("2013-01-02 18:00"), 8];
        yield return [DateTime.Parse("2013-01-02 18:29"), 8];

        yield return [DateTime.Parse("2013-01-02 18:30"), 0];
    }

    public static IEnumerable<object?[]> MultipleTollPassesWithinAnHourAndExpectedAmount()
    {
        yield return [
            new []
            {
                DateTime.Parse("2013-01-02 04:59"),
                DateTime.Parse("2013-01-02 05:59"),
            },
            0
        ];

        yield return [
            new []
            {
                DateTime.Parse("2013-01-02 05:59"),
                DateTime.Parse("2013-01-02 06:00"),
                DateTime.Parse("2013-01-02 06:02"),
            },
            8
        ];

        yield return [
            new []
            {
                DateTime.Parse("2013-01-02 06:00"),
                DateTime.Parse("2013-01-02 06:59"),
            },
            13
        ];

        yield return [
            new []
            {
                DateTime.Parse("2013-01-02 07:59"),
                DateTime.Parse("2013-01-02 08:58:59"),
            },
            18
        ];

    }

    public static IEnumerable<object?[]> MultipleTollPassesSpanningMultipleHoursAndExpectedAmount()
    {
        yield return [
            new []
            {
                DateTime.Parse("2013-01-02 04:59"),
                DateTime.Parse("2013-01-02 05:59"),
                DateTime.Parse("2013-01-02 18:30"),
            },
            0
        ];

        // TODO: Check how this should be aggregated
        yield return [
            new []
            {
                DateTime.Parse("2013-01-02 05:59"), // 0
                DateTime.Parse("2013-01-02 06:00"), // 8
                DateTime.Parse("2013-01-02 06:30"), // 13
                DateTime.Parse("2013-01-02 07:00"), // 18
            },
            13 + 18
        ];

    }

    private class TestVehicle(string vehicleType) : Vehicle
    {
        public static readonly TestVehicle TolledVehicle = new("Car");

        public string GetVehicleType()
        {
            return vehicleType;
        }
    }
}