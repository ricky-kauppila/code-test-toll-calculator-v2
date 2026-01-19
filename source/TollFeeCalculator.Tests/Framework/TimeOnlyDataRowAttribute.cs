namespace TollFeeCalculator.Tests.Framework;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class TimeOnlyDataRowAttribute(params string[] timeStrings)
    : DataRowAttribute([.. timeStrings.Select(TimeOnly.Parse)]);