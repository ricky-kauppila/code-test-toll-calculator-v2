namespace TollFeeCalculator.Tests;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class DateTimeDataRowAttribute(params string[] dateTimeStrings)
    : DataRowAttribute([..dateTimeStrings.Select(DateTime.Parse)]);

[TestClass]
public class TollIntervalTests
{
    private static readonly DateTime TenAm = DateTime.Parse("2026-01-18 10:00");

    [TestMethod]
    [DateTimeDataRow("2026-01-18 10:00", "2026-01-18 10:00")]
    [DateTimeDataRow("2026-01-18 10:01", "2026-01-18 10:00")]
    public void CreateInterval_GivenInvalidIntervalDates_ThrowsArgumentException(DateTime start, DateTime end)
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentException>(() =>
        {
            _ = new TollInterval(
                start,
                end);
        });
    }

    [TestMethod]
    [DateTimeDataRow("2026-01-18 10:00", "2026-01-18 11:00")]
    [DateTimeDataRow("2026-01-18 10:01:39.912", "2026-01-18 11:01:39.912")]
    public void CreateOnHourInterval_CreatesExpectedInterval(DateTime start, DateTime end)
    {
        // Arrange & Act
        var result = TollInterval.OneHour(start);

        // Assert
        Assert.AreEqual(start, result.Start);
        Assert.AreEqual(end, result.End);
    }

    [TestMethod]
    [DateTimeDataRow("2026-01-18 10:00")]
    [DateTimeDataRow("2026-01-18 10:30")]
    [DateTimeDataRow("2026-01-18 10:59:59.999")]
    public void IsInInterval_GivenDateTimeInInterval_ReturnsTrue(DateTime input)
    {
        // Arrange
        var interval = TollInterval.OneHour(TenAm);

        // Act
        var result = interval.IsInInterval(input);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    [DateTimeDataRow("2026-01-17 10:30")]
    [DateTimeDataRow("2026-01-19 10:30")]
    [DateTimeDataRow("2026-01-18 09:59:59.999")]
    [DateTimeDataRow("2026-01-18 11:00")]
    public void IsInInterval_GivenDateTimeOutsideInterval_ReturnsFalse(DateTime input)
    {
        // Arrange
        var interval = TollInterval.OneHour(TenAm);

        // Act
        var result = interval.IsInInterval(input);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void UpdateFee_GivenHigherValue_UpdatesFee()
    {
        // Arrange
        var interval = TollInterval.OneHour(TenAm);
        interval.UpdateFee(10);
     
        // Act
        interval.UpdateFee(20);
        
        // Assert
        Assert.AreEqual(20, interval.Fee);
    }

    [TestMethod]
    public void UpdateFee_GivenLowerValue_DoesNotUpdateFee()
    {
        // Arrange
        var interval = TollInterval.OneHour(TenAm);
        interval.UpdateFee(20);
        
        // Act
        interval.UpdateFee(10);
        
        // Assert
        Assert.AreEqual(20, interval.Fee);
    }

}