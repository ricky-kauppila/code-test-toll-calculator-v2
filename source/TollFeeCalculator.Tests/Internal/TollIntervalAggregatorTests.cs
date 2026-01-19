using TollFeeCalculator.Internal;
using TollFeeCalculator.Tests.Framework;

namespace TollFeeCalculator.Tests.Internal;

[TestClass]
public class TollIntervalAggregatorTests
{
    [TestMethod]
    public void AggregateHourly_GivenMultiplePassesPerInterval_ReturnsHourlyIntervalWithExpectedFee()
    {
        // Arrange
        var expected = new[]
        {
            TollInterval.OneHourFrom(DateTime.Parse("2026-01-19 05:00"), 3),
            TollInterval.OneHourFrom(DateTime.Parse("2026-01-19 06:00"), 12)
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