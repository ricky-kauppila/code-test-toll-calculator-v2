namespace TollFeeCalculator.Tests;

[TestClass]
public class TollIntervalAggregatorTests
{
    [TestMethod]
    public void AggregateHourly_GivenMultiplePassesPerInterval_ReturnsHourlyIntervalWithExpectedFee()
    {
        // Arrange
        var expected = new[]
        {
            TollInterval.OneHour(DateTime.Parse("2026-01-19 05:00"), 3),
            TollInterval.OneHour(DateTime.Parse("2026-01-19 06:00"), 12)
        };

        var aggregator = new TollIntervalAggregator();
        aggregator.RegisterTollPassing(DateTime.Parse("2026-01-19 05:00"), 3);
        aggregator.RegisterTollPassing(DateTime.Parse("2026-01-19 06:00"), 9);
        aggregator.RegisterTollPassing(DateTime.Parse("2026-01-19 06:30"), 12);

        // Act
        var result = aggregator.AggregateHourly().ToList();

        // Assert
        CollectionAssert.AreEqual(expected, result, TollIntervalComparer.Instance);
    }
}