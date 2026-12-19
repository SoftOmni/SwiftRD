using System;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct TupleExpressions
{
    public BracePolicy TupleParenthesisPolicy { get; }

    public bool AllowLeadingComma { get; }

    public MaximumElementLimit MaximumIdentifiersConsecutiveBeforeColonAndMisplacedExpressionsLimit { get; }

    public MaximumElementLimit MaximumIdentifiersBeforeColonAfterMisplacedExpressionLimit { get; }

    public MaximumElementLimit MaximumIdentifiersBeforeColonOverallLimit { get; }

    public MaximumElementLimit MaximumIdentifiersAfterColonBeforeExpressionsLimit { get; }

    public MaximumElementLimit MaximumIdentifiersAfterColonAfterExpressionsLimit { get; }

    public MaximumElementLimit MaximumIdentifiersAfterColonOverallLimit { get; }

    public MaximumElementLimit MaximumExpressionsBeforeColonBeforeIdentifierLimit { get; }

    public MaximumElementLimit MaximumExpressionsBeforeColonAfterIdentifierLimit { get; }

    public MaximumElementLimit MaximumExpressionsOverallBeforeColonLimit { get; }

    public MaximumElementLimit MaximumExpressionsAfterColonBeforeMisplacedIdentifiersLimit { get; }

    public MaximumElementLimit MaximumExpressionsAfterColonAfterMisplacedIdentifiersLimit { get; }

    public MaximumElementLimit MaximumExpressionsOverallAfterColonLimit { get; }

    public bool AllowMissingColon { get; }

    public bool AllowedMissingColonLeadsToIdentifierExpressionMatchingUp { get; }

    public LocalWhitespacePolicies WhitespacePolicies { get; }

    public TupleExpressions(BracePolicy tupleParenthesisPolicy, bool allowLeadingComma,
        MaximumElementLimit maximumIdentifiersConsecutiveBeforeColonAndMisplacedExpressionsLimit,
        MaximumElementLimit maximumIdentifiersBeforeColonAfterMisplacedExpressionLimit,
        MaximumElementLimit maximumIdentifiersBeforeColonOverallLimit,
        MaximumElementLimit maximumIdentifiersAfterColonBeforeExpressionsLimit,
        MaximumElementLimit maximumIdentifiersAfterColonAfterExpressionsLimit,
        MaximumElementLimit maximumIdentifiersAfterColonOverallLimit,
        MaximumElementLimit maximumExpressionsBeforeColonBeforeIdentifierLimit,
        MaximumElementLimit maximumExpressionsBeforeColonAfterIdentifierLimit,
        MaximumElementLimit maximumExpressionsOverallBeforeColonLimit,
        MaximumElementLimit maximumExpressionsAfterColonBeforeMisplacedIdentifiersLimit,
        MaximumElementLimit maximumExpressionsAfterColonAfterMisplacedIdentifiersLimit,
        MaximumElementLimit maximumExpressionsOverallAfterColonLimit, bool allowMissingColon,
        bool allowedMissingColonLeadsToIdentifierExpressionMatchingUp, LocalWhitespacePolicies whitespacePolicies)
    {
        string? errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(
                maximumIdentifiersConsecutiveBeforeColonAndMisplacedExpressionsLimit,
                "consecutive pre-colon and misplaced expression identifier", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage,
                nameof(maximumIdentifiersConsecutiveBeforeColonAndMisplacedExpressionsLimit));
        }

        errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(maximumIdentifiersBeforeColonOverallLimit,
                "maximum pre-colon identifier", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(maximumIdentifiersBeforeColonOverallLimit));
        }

        errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(
                maximumExpressionsAfterColonAfterMisplacedIdentifiersLimit,
                "consecutive post-colon and misplaced identifier expression", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage,
                nameof(maximumExpressionsAfterColonAfterMisplacedIdentifiersLimit));
        }

        errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(maximumExpressionsOverallAfterColonLimit,
                "maximum post-colon expression", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(maximumExpressionsOverallAfterColonLimit));
        }

        TupleParenthesisPolicy = tupleParenthesisPolicy;
        AllowLeadingComma = allowLeadingComma;
        MaximumIdentifiersConsecutiveBeforeColonAndMisplacedExpressionsLimit =
            maximumIdentifiersConsecutiveBeforeColonAndMisplacedExpressionsLimit;
        MaximumIdentifiersBeforeColonAfterMisplacedExpressionLimit =
            maximumIdentifiersBeforeColonAfterMisplacedExpressionLimit;
        MaximumIdentifiersBeforeColonOverallLimit = maximumIdentifiersBeforeColonOverallLimit;
        MaximumIdentifiersAfterColonBeforeExpressionsLimit = maximumIdentifiersAfterColonBeforeExpressionsLimit;
        MaximumIdentifiersAfterColonAfterExpressionsLimit = maximumIdentifiersAfterColonAfterExpressionsLimit;
        MaximumIdentifiersAfterColonOverallLimit = maximumIdentifiersAfterColonOverallLimit;
        MaximumExpressionsBeforeColonBeforeIdentifierLimit = maximumExpressionsBeforeColonBeforeIdentifierLimit;
        MaximumExpressionsBeforeColonAfterIdentifierLimit = maximumExpressionsBeforeColonAfterIdentifierLimit;
        MaximumExpressionsOverallBeforeColonLimit = maximumExpressionsOverallBeforeColonLimit;
        MaximumExpressionsAfterColonBeforeMisplacedIdentifiersLimit =
            maximumExpressionsAfterColonBeforeMisplacedIdentifiersLimit;
        MaximumExpressionsAfterColonAfterMisplacedIdentifiersLimit =
            maximumExpressionsAfterColonAfterMisplacedIdentifiersLimit;
        MaximumExpressionsOverallAfterColonLimit = maximumExpressionsOverallAfterColonLimit;
        AllowMissingColon = allowMissingColon;
        AllowedMissingColonLeadsToIdentifierExpressionMatchingUp =
            allowedMissingColonLeadsToIdentifierExpressionMatchingUp;
        WhitespacePolicies = whitespacePolicies;
    }

    public readonly struct LocalWhitespacePolicies
    {
        public WhitespacePolicy ElementToColonPolicy { get; }

        public WhitespacePolicy ColonToElementPolicy { get; }

        public WhitespacePolicy ColonToColonOverallPolicy { get; }

        public WhitespacePolicy IdentifierToIdentifierPreColonPolicy { get; }

        public WhitespacePolicy IdentifierToIdentifierPreColonOverallPolicy { get; }

        public WhitespacePolicy IdentifierToIdentifierPostColonPolicy { get; }

        public WhitespacePolicy IdentifierToIdentifierPostColonOverallPolicy { get; }
        
        // TODO: Finish these
    }
}
