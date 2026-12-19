using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct SelfAndSuperExpressions(
    bool allowMissingFollowupToPeriod,
    MaximumElementLimit allowedPeriodsInFrontOfSubscriptTerm,
    MaximumElementLimit consecutivePeriodsAllowed,
    MaximumElementLimit maximumTerms,
    MaximumElementLimit maximumInitTermsAllowed,
    FunctionCalls subscriptCallArgumentPolicies,
    BracePolicy bracket,
    SelfAndSuperExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public bool AllowMissingFollowupToPeriod { get; } = allowMissingFollowupToPeriod;

    public MaximumElementLimit AllowedPeriodsInFrontOfSubscriptTerm { get; } = allowedPeriodsInFrontOfSubscriptTerm;

    public MaximumElementLimit ConsecutivePeriodsAllowed { get; } = consecutivePeriodsAllowed;

    public MaximumElementLimit MaximumTerms { get; } = maximumTerms;

    public MaximumElementLimit MaximumInitTermsAllowed { get; } = maximumInitTermsAllowed;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public FunctionCalls SubscriptCallArgumentPolicies { get; } = subscriptCallArgumentPolicies;

    public BracePolicy Bracket { get; } = bracket;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy keywordToPeriodPolicy,
        WhitespacePolicy periodToIdentifierPolicy,
        WhitespacePolicy periodToPeriodConsecutivePolicy,
        WhitespacePolicy periodToPeriodOverallPolicy,
        WhitespacePolicy termStartToTermStartOverallPolicy,
        WhitespacePolicy termEndToTermEndOverallPolicy,
        WhitespacePolicy termStartToTermEndOverallPolicy,
        WhitespacePolicy periodToInitPolicy,
        WhitespacePolicy periodToSubscriptBracePolicy,
        WhitespacePolicy braceToPeriodPolicy,
        WhitespacePolicy identifierToPeriodPolicy)
    {
        public WhitespacePolicy KeywordToPeriodPolicy { get; } = keywordToPeriodPolicy;

        public WhitespacePolicy PeriodToIdentifierPolicy { get; } = periodToIdentifierPolicy;

        public WhitespacePolicy PeriodToPeriodConsecutivePolicy { get; } = periodToPeriodConsecutivePolicy;

        public WhitespacePolicy PeriodToPeriodOverallPolicy { get; } = periodToPeriodOverallPolicy;

        public WhitespacePolicy TermStartToTermStartOverallPolicy { get; } = termStartToTermStartOverallPolicy;

        public WhitespacePolicy TermEndToTermEndOverallPolicy { get; } = termEndToTermEndOverallPolicy;

        public WhitespacePolicy TermStartToTermEndOverallPolicy { get; } = termStartToTermEndOverallPolicy;

        public WhitespacePolicy PeriodToInitPolicy { get; } = periodToInitPolicy;

        public WhitespacePolicy PeriodToSubscriptBracePolicy { get; } = periodToSubscriptBracePolicy;

        public WhitespacePolicy BraceToPeriodPolicy { get; } = braceToPeriodPolicy;

        public WhitespacePolicy IdentifierToPeriodPolicy { get; } = identifierToPeriodPolicy;
    }
}