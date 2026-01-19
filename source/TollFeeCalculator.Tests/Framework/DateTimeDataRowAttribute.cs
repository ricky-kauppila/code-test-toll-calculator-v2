namespace TollFeeCalculator.Tests.Framework;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class DateTimeDataRowAttribute(params string[] dateTimeStrings)
    : DataRowAttribute([..dateTimeStrings.Select(DateTime.Parse)]);