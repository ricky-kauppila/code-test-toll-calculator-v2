using System.Collections;
using TollFeeCalculator.Internal;

namespace TollFeeCalculator.Tests.Framework;

internal class TollIntervalComparer : 
    IEqualityComparer<TollInterval>, 
    IEqualityComparer, 
    IComparer
{
    public static TollIntervalComparer Instance { get; } = new();

    private TollIntervalComparer()
    {
    }

    public bool Equals(TollInterval? x, TollInterval? y)
    {
        if (ReferenceEquals(x, y))
        {
            return true;
        }

        return x != null && y != null &&
               x.Start.Equals(y.Start) &&
               x.End.Equals(y.End) &&
               x.Fee == y.Fee;
    }

    public int GetHashCode(TollInterval obj)
    {
        return HashCode.Combine(obj.Start, obj.End, obj.Fee);
    }

    bool IEqualityComparer.Equals(object? x, object? y)
    {
        if (ReferenceEquals(x, y))
        {
            return true;
        }

        return x is TollInterval xInterval &&
               y is TollInterval yInterval &&
               Equals(xInterval, yInterval);
    }

    int IEqualityComparer.GetHashCode(object obj)
    {
        return obj is TollInterval interval
            ? GetHashCode(interval)
            : throw new ArgumentException("Object is not of type TollInterval.", nameof(obj));
    }

    public int Compare(object? x, object? y)
    {
        return ((IEqualityComparer)this).Equals(x, y) ? 0 : -1;
    }
}