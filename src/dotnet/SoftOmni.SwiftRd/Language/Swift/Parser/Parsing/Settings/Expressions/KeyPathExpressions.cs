namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct KeyPathExpressions(
    bool allowMissingPeriodBetweenSlashAndKeyPathComponents,
    MaximumElementLimit maximumConsecutiveEmptyComponentsLimit,
    MaximumElementLimit maximumEmptyComponentsLimit,
    bool allowTrailingPeriod,
    bool componentWithNoIdentifiersCountsAsEmptyEvenIfItHoldsSimplePrefix,
    bool componentWithNoIdentifiersCountsAsEmptyEvenIfItHoldsArguments,
    bool componentWithNoIdentifiersCountsAsEmptyEvenIfItHoldsSelf,
    KeyPathExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public bool AllowMissingPeriodBetweenSlashAndKeyPathComponents { get; } = allowMissingPeriodBetweenSlashAndKeyPathComponents;

    public MaximumElementLimit MaximumConsecutiveEmptyComponentsLimit { get; } = maximumConsecutiveEmptyComponentsLimit;

    public MaximumElementLimit MaximumEmptyComponentsLimit { get; } = maximumEmptyComponentsLimit;

    public bool AllowTrailingPeriod { get; } = allowTrailingPeriod;

    public bool ComponentWithNoIdentifiersCountsAsEmptyEvenIfItHoldsSimplePrefix { get; } = componentWithNoIdentifiersCountsAsEmptyEvenIfItHoldsSimplePrefix;

    public bool ComponentWithNoIdentifiersCountsAsEmptyEvenIfItHoldsArguments { get; } = componentWithNoIdentifiersCountsAsEmptyEvenIfItHoldsArguments;

    public bool ComponentWithNoIdentifiersCountsAsEmptyEvenIfItHoldsSelf { get; } = componentWithNoIdentifiersCountsAsEmptyEvenIfItHoldsSelf;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies
    {
        
    }
}
