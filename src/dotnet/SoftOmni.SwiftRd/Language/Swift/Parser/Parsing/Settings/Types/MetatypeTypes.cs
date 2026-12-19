using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public readonly struct MetatypeTypes(
    bool allowMissingPeriod,
    MaximumElementLimit maximumConsecutivePeriodsLimit,
    MetatypeTypes.LocalWhitespacePolicies whitespacePolicies)
{
    public bool AllowMissingPeriod { get; } = allowMissingPeriod;

    public MaximumElementLimit MaximumConsecutivePeriodsLimit { get; } = maximumConsecutivePeriodsLimit;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy typeToPeriodPolicy,
        WhitespacePolicy periodToTypeKeywordPolicy,
        WhitespacePolicy periodToProtocolKeywordPolicy,
        WhitespacePolicy periodToPeriodPolicy)
    {
        public WhitespacePolicy TypeToPeriodPolicy { get; } = typeToPeriodPolicy;

        public WhitespacePolicy PeriodToTypeKeywordPolicy { get; } = periodToTypeKeywordPolicy;

        public WhitespacePolicy PeriodToProtocolKeywordPolicy { get; } = periodToProtocolKeywordPolicy;

        public WhitespacePolicy PeriodToPeriodPolicy { get; } = periodToPeriodPolicy;
    }
}
