using System;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct ImplicitMemberExpressions
{
    public bool AllowMissingIdentifier { get; }

    public bool AllowMissingPostfixExpression { get; }

    public bool AllowMissingLeadingPeriodIfIdentifierPresent { get; }

    public bool AllowDanglingPeriod { get; }

    public MaximumElementLimit ConsecutiveLeadingPeriodsLimit { get; }

    public MaximumElementLimit ConsecutiveFollowupPeriodsLimit { get; }

    public MaximumElementLimit OverallLeadingAndFollowupPeriodCountLimit { get; }

    public MaximumElementLimit MaximumConsecutiveIdentifiers { get; }
    
    public LocalWhitespacePolicies WhitespacePolicies { get; }

    public ImplicitMemberExpressions(bool allowMissingIdentifier,
        bool allowMissingPostfixExpression,
        bool allowMissingLeadingPeriodIfIdentifierPresent,
        bool allowDanglingPeriod,
        MaximumElementLimit consecutiveLeadingPeriodsLimit,
        MaximumElementLimit consecutiveFollowupPeriodsLimit,
        MaximumElementLimit overallLeadingAndFollowupPeriodCountLimit,
        MaximumElementLimit maximumConsecutiveIdentifiers, LocalWhitespacePolicies whitespacePolicies)
    {
        string? errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(consecutiveLeadingPeriodsLimit,
                "consecutive identifier preceding period", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(consecutiveLeadingPeriodsLimit));
        }
        
        errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(consecutiveFollowupPeriodsLimit,
                "consecutive identifier followup period", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(consecutiveFollowupPeriodsLimit));
        }
        
        errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(overallLeadingAndFollowupPeriodCountLimit,
                "period", 2);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(overallLeadingAndFollowupPeriodCountLimit));
        }
        
        errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(maximumConsecutiveIdentifiers,
                "consecutive identifier", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(maximumConsecutiveIdentifiers));
        }

        AllowMissingIdentifier = allowMissingIdentifier;
        AllowMissingPostfixExpression = allowMissingPostfixExpression;
        AllowMissingLeadingPeriodIfIdentifierPresent = allowMissingLeadingPeriodIfIdentifierPresent;
        AllowDanglingPeriod = allowDanglingPeriod;
        ConsecutiveLeadingPeriodsLimit = consecutiveLeadingPeriodsLimit;
        ConsecutiveFollowupPeriodsLimit = consecutiveFollowupPeriodsLimit;
        OverallLeadingAndFollowupPeriodCountLimit = overallLeadingAndFollowupPeriodCountLimit;
        MaximumConsecutiveIdentifiers = maximumConsecutiveIdentifiers;
        WhitespacePolicies = whitespacePolicies;
    }

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy periodToIdentifierPolicy,
        WhitespacePolicy identifierToPeriodPolicy,
        WhitespacePolicy periodToPostfixExpression,
        WhitespacePolicy periodToPeriodPolicy)
    {
        public WhitespacePolicy PeriodToIdentifierPolicy { get; } = periodToIdentifierPolicy;

        public WhitespacePolicy IdentifierToPeriodPolicy { get; } = identifierToPeriodPolicy;

        public WhitespacePolicy PeriodToPostfixExpression { get; } = periodToPostfixExpression;

        public WhitespacePolicy PeriodToPeriodPolicy { get; } = periodToPeriodPolicy;
    }
}