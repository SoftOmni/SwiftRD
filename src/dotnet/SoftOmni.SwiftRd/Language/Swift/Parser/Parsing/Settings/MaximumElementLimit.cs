using System;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings;

public readonly struct MaximumElementLimit
{
    public const int InfiniteQuantityTolerated = -1;

    public const int NoTolerance = 0;

    public MaximumElementLimit(bool allowsElements)
    {
        MaximumAllowedAmountLimit = allowsElements ? InfiniteQuantityTolerated : NoTolerance;
    }

    public MaximumElementLimit(int maximumAllowedAmountLimit)
    {
        if (maximumAllowedAmountLimit < 0 && maximumAllowedAmountLimit != InfiniteQuantityTolerated)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumAllowedAmountLimit), 
                $"The maximum tolerated value must be positive or for an infinite tolerance " +
                $"{InfiniteQuantityTolerated} but was {maximumAllowedAmountLimit}");
        }
        
        MaximumAllowedAmountLimit = maximumAllowedAmountLimit;
    }

    public MaximumElementLimit(int maximumAllowedAmountLimit, string elementName)
    {
        if (maximumAllowedAmountLimit < 0 && maximumAllowedAmountLimit != InfiniteQuantityTolerated)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumAllowedAmountLimit), 
                $"The maximum tolerated {elementName} value must be positive or for an infinite tolerance " +
                $"{InfiniteQuantityTolerated} but was {maximumAllowedAmountLimit}");
        }
        
        MaximumAllowedAmountLimit = maximumAllowedAmountLimit;
    }

    public int MaximumAllowedAmountLimit { get; }
    
    public bool IsAllowed() => MaximumAllowedAmountLimit != NoTolerance;

    public bool IsAllowed(int numberOfConsecutiveImports)
    {
        return MaximumAllowedAmountLimit == InfiniteQuantityTolerated ||
               MaximumAllowedAmountLimit >= numberOfConsecutiveImports;
    }

    public bool IsNotAllowed() => MaximumAllowedAmountLimit == NoTolerance;

    public bool IsInfiniteQuantityAllowed() => MaximumAllowedAmountLimit == InfiniteQuantityTolerated;

    public static MaximumElementLimit CreateNotAllowedValue()
    {
        return new MaximumElementLimit(NoTolerance);
    }

    public static MaximumElementLimit CreateInfiniteQuantityAllowedValue()
    {
        return new MaximumElementLimit(InfiniteQuantityTolerated);
    }

    public static MaximumElementLimit CreateAllowedValue(int amount)
    {
        return new MaximumElementLimit(amount);
    }

    public static MaximumElementLimit CreateAllowedValue(int amount, string elementName)
    {
        return new MaximumElementLimit(amount, elementName);
    }

    public static bool IsLegalAllowedValue(int amount) => amount is >= 0 or InfiniteQuantityTolerated;

    public static implicit operator int(MaximumElementLimit maximumElementLimit)
    {
        return maximumElementLimit.MaximumAllowedAmountLimit;
    }

    public static explicit operator MaximumElementLimit(int maximumElementLimit)
    {
        return new MaximumElementLimit(maximumElementLimit);
    }

    public static explicit operator MaximumElementLimit(bool allowsElements)
    {
        return new MaximumElementLimit(allowsElements);
    }

    public static bool operator ==(MaximumElementLimit left, MaximumElementLimit right)
    {
        return left.MaximumAllowedAmountLimit == right.MaximumAllowedAmountLimit;
    }

    public static bool operator ==(int left, MaximumElementLimit right)
    {
        return left == right.MaximumAllowedAmountLimit;
    }

    public static bool operator ==(MaximumElementLimit left, int right)
    {
        return left.MaximumAllowedAmountLimit == right;
    }

    public static bool operator !=(MaximumElementLimit left, MaximumElementLimit right)
    {
        return left.MaximumAllowedAmountLimit != right.MaximumAllowedAmountLimit;
    }

    public static bool operator !=(int left, MaximumElementLimit right)
    {
        return left != right.MaximumAllowedAmountLimit;
    }

    public static bool operator !=(MaximumElementLimit left, int right)
    {
        return left.MaximumAllowedAmountLimit != right;
    }

    public static bool operator <(MaximumElementLimit left, MaximumElementLimit right)
    {
        return left.MaximumAllowedAmountLimit < right.MaximumAllowedAmountLimit;
    }

    public static bool operator <(int left, MaximumElementLimit right)
    {
        return left < right.MaximumAllowedAmountLimit;
    }

    public static bool operator <(MaximumElementLimit left, int right)
    {
        return left.MaximumAllowedAmountLimit < right;
    }

    public static bool operator <=(MaximumElementLimit left, MaximumElementLimit right)
    {
        return left.MaximumAllowedAmountLimit <= right.MaximumAllowedAmountLimit;
    }

    public static bool operator <=(int left, MaximumElementLimit right)
    {
        return left <= right.MaximumAllowedAmountLimit;
    }

    public static bool operator <=(MaximumElementLimit left, int right)
    {
        return left.MaximumAllowedAmountLimit <= right;
    }

    public static bool operator >(MaximumElementLimit left, MaximumElementLimit right)
    {
        return left.MaximumAllowedAmountLimit > right.MaximumAllowedAmountLimit;
    }

    public static bool operator >(int left, MaximumElementLimit right)
    {
        return left > right.MaximumAllowedAmountLimit;
    }

    public static bool operator >(MaximumElementLimit left, int right)
    {
        return left.MaximumAllowedAmountLimit > right;
    }

    public static bool operator >=(MaximumElementLimit left, MaximumElementLimit right)
    {
        return left.MaximumAllowedAmountLimit >= right.MaximumAllowedAmountLimit;
    }

    public static bool operator >=(int left, MaximumElementLimit right)
    {
        return left >= right.MaximumAllowedAmountLimit;
    }

    public static bool operator >=(MaximumElementLimit left, int right)
    {
        return left.MaximumAllowedAmountLimit >= right;
    }

    public override bool Equals(object? obj)
    {
        return MaximumAllowedAmountLimit.Equals(obj);
    }

    public bool Equals(MaximumElementLimit other)
    {
        return MaximumAllowedAmountLimit == other.MaximumAllowedAmountLimit;
    }

    public bool Equals(int other)
    {
        return MaximumAllowedAmountLimit == other;
    }

    public override int GetHashCode()
    {
        return MaximumAllowedAmountLimit;
    }
}
