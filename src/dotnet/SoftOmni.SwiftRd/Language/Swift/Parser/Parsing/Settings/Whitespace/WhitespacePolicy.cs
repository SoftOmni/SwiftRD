using System;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

public readonly struct WhitespacePolicy
{
    public MaximumElementLimit MaxToleratedNewLines { get; }

    public MaximumElementLimit MaxToleratedSpaces { get; }

    public MaximumElementLimit MaxToleratedTabs { get; }

    public MaximumElementLimit MaxToleratedCombinedSpacesAndTabs { get; }

    public int TabToSpaceRatioForCombinedCalculations { get; }

    public MaximumElementLimit MaxToleratedSpacesPerLine { get; }

    public MaximumElementLimit MaxToleratedTabsPerLine { get; }

    public Func<char, int, bool>? ToleranceFunction { get; }

    public bool UseToleranceFunction { get; }

    public bool AcceptsNewLines => MaxToleratedNewLines.IsAllowed();

    public bool AcceptsSpaces => MaxToleratedSpaces.IsAllowed();

    public bool AcceptsTabs => MaxToleratedTabs.IsAllowed();

    public static WhitespacePolicy InfiniteTolerance() => new(MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
        MaximumElementLimit.CreateInfiniteQuantityAllowedValue(), MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
        MaximumElementLimit.CreateInfiniteQuantityAllowedValue(), 4, 
        MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
        MaximumElementLimit.CreateInfiniteQuantityAllowedValue());

    public WhitespacePolicy(MaximumElementLimit maxToleratedNewLines, MaximumElementLimit maxToleratedSpaces, MaximumElementLimit maxToleratedTabs,
        MaximumElementLimit maxToleratedCombinedSpacesAndTabs, int tabToSpaceRatioForCombinedCalculations,
        MaximumElementLimit maxToleratedSpacesPerLine, MaximumElementLimit maxToleratedTabsPerLine, Func<char, int, bool>? toleranceFunction = null,
        bool useToleranceFunction = false
    )
    {
        if (tabToSpaceRatioForCombinedCalculations < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tabToSpaceRatioForCombinedCalculations),
                $"you can't have a negative tab to space ration for combined calculations but you passed {tabToSpaceRatioForCombinedCalculations}");
        }

        MaxToleratedNewLines = maxToleratedNewLines;
        MaxToleratedSpaces = maxToleratedSpaces;
        MaxToleratedTabs = maxToleratedTabs;

        MaxToleratedCombinedSpacesAndTabs = maxToleratedCombinedSpacesAndTabs;
        MaxToleratedSpacesPerLine = maxToleratedSpacesPerLine;
        MaxToleratedTabsPerLine = maxToleratedTabsPerLine;

        TabToSpaceRatioForCombinedCalculations = tabToSpaceRatioForCombinedCalculations;

        if (toleranceFunction is null && useToleranceFunction)
        {
            throw new ArgumentException(
                $"The {nameof(useToleranceFunction)} parameter was set to true but the " +
                $"toleranceFunction passed or not passed (is null by default) was null", nameof(toleranceFunction));
        }

        UseToleranceFunction = useToleranceFunction;
        ToleranceFunction = toleranceFunction;
    }
}