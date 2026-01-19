using TollFeeCalculator.Tests.Framework;

namespace TollFeeCalculator.Tests;

[TestClass]
public class FeeTimeTableTests(TestContext testContext)
{
    private readonly FeeTimeTable _feeTimeTable = new FeeTimeTable()
        .WithFee(TimeOnly.Parse("06:00"), TimeOnly.Parse("06:30"), 10)
        .WithFee(TimeOnly.Parse("06:30"), TimeOnly.Parse("07:00"), 20)
        .WithFee(TimeOnly.Parse("07:00"), TimeOnly.Parse("07:30"), 30);

    [TestMethod]
    [DataRow("06:00", 10)]
    [DataRow("06:29:59.999", 10)]
    [DataRow("06:30", 20)]
    public void TryGetFee_GivenTimeInInterval_ReturnsTrueAndFee(string timeString, int expectedFee)
    {
        // Act
        Assert.IsTrue(_feeTimeTable.TryGetFee(TimeOnly.Parse(timeString), out var fee));

        // Assert
        Assert.AreEqual(expectedFee, fee);
    }

    [TestMethod]
    [TimeOnlyDataRow("05:00")]
    [TimeOnlyDataRow("07:30")]
    [TimeOnlyDataRow("08:00")]
    public void TryGetFee_GivenTimeNotInTable_ReturnsFalseAndZeroFee(TimeOnly time)
    {
        // Act
        Assert.IsFalse(_feeTimeTable.TryGetFee(time, out var fee));

        // Assert
        Assert.AreEqual(0, fee);
    }

    [TestMethod]
    [TimeOnlyDataRow("05:00", "06:00:01")]
    [TimeOnlyDataRow("07:29:59", "08:00")]
    [TimeOnlyDataRow("05:00", "08:00")]
    public void WithFee_GivenOverlappingPeriod_Throws(TimeOnly start, TimeOnly end)
    {
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _ = _feeTimeTable.WithFee(start, end, 0));
        testContext.WriteLine($"Exception message: {exception.Message}");
    }
}