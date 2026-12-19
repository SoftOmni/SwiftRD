using System;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct FunctionCalls
{
    public BracePolicy ArgumentsParenthesisBracePolicies { get; }

    public bool AllowLeadingComma { get; }

    public MaximumElementLimit MaximumIdentifiersConsecutiveBeforeColonAndMisplacedExpressionsLimit { get; }
    
    public MaximumElementLimit MaximumOperatorsConsecutiveBeforeColonAndMisplacedExpressionsLimit { get; }

    public MaximumElementLimit MaximumIdentifiersBeforeColonAfterMisplacedExpressionLimit { get; }
    
    public MaximumElementLimit MaximumOperatorsBeforeColonAfterMisplacedExpressionLimit { get; }

    public MaximumElementLimit MaximumIdentifiersBeforeColonOverallLimit { get; }
    
    public MaximumElementLimit MaximumOperatorsBeforeColonOverallLimit { get; }

    public MaximumElementLimit MaximumIdentifiersAfterColonBeforeExpressionsLimit { get; }
    
    public MaximumElementLimit MaximumOperatorsAfterColonBeforeExpressionsLimit { get; }

    public MaximumElementLimit MaximumIdentifiersAfterColonAfterExpressionsLimit { get; }
    
    public MaximumElementLimit MaximumOperatorsAfterColonAfterExpressionsLimit { get; }

    public MaximumElementLimit MaximumIdentifiersAfterColonOverallLimit { get; }
    
    public MaximumElementLimit MaximumOperatorsAfterColonOverallLimit { get; }

    public MaximumElementLimit MaximumExpressionsBeforeColonBeforeIdentifierLimit { get; }

    public MaximumElementLimit MaximumExpressionsBeforeColonAfterIdentifierLimit { get; }

    public MaximumElementLimit MaximumExpressionsOverallBeforeColonLimit { get; }

    public MaximumElementLimit MaximumExpressionsAfterColonBeforeMisplacedIdentifiersLimit { get; }

    public MaximumElementLimit MaximumExpressionsAfterColonAfterMisplacedIdentifiersLimit { get; }

    public MaximumElementLimit MaximumExpressionsOverallAfterColonLimit { get; }

    public bool AllowMissingColon { get; }

    public bool AllowedMissingColonLeadsToIdentifierExpressionMatchingUp { get; }

    public LocalWhitespacePolicies WhitespacePolicies { get; }

    public FunctionCalls(BracePolicy argumentsParenthesisBracePolicies, bool allowLeadingComma,
        bool nonConformantArgumentFormsCauseStop, bool nonConformantArgumentValuesCauseStop,
        MaximumElementLimit maximumIdentifiersConsecutiveBeforeColonAndMisplacedExpressionsLimit,
        MaximumElementLimit maximumOperatorsConsecutiveBeforeColonAndMisplacedExpressionsLimit,
        MaximumElementLimit maximumIdentifiersBeforeColonAfterMisplacedExpressionLimit,
        MaximumElementLimit maximumOperatorsBeforeColonAfterMisplacedExpressionLimit,
        MaximumElementLimit maximumIdentifiersBeforeColonOverallLimit,
        MaximumElementLimit maximumOperatorsBeforeColonOverallLimit,
        MaximumElementLimit maximumIdentifiersAfterColonBeforeExpressionsLimit,
        MaximumElementLimit maximumOperatorsAfterColonBeforeExpressionsLimit,
        MaximumElementLimit maximumIdentifiersAfterColonAfterExpressionsLimit,
        MaximumElementLimit maximumOperatorsAfterColonAfterExpressionsLimit,
        MaximumElementLimit maximumIdentifiersAfterColonOverallLimit,
        MaximumElementLimit maximumOperatorsAfterColonOverallLimit,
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
                maximumOperatorsConsecutiveBeforeColonAndMisplacedExpressionsLimit,
                "consecutive pre-colon and misplaced expression operator", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage,
                nameof(maximumOperatorsConsecutiveBeforeColonAndMisplacedExpressionsLimit));
        }

        errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(maximumOperatorsBeforeColonOverallLimit,
                "maximum pre-colon operator", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(maximumOperatorsBeforeColonOverallLimit));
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

        ArgumentsParenthesisBracePolicies = argumentsParenthesisBracePolicies;
        AllowLeadingComma = allowLeadingComma;
        MaximumIdentifiersConsecutiveBeforeColonAndMisplacedExpressionsLimit =
            maximumIdentifiersConsecutiveBeforeColonAndMisplacedExpressionsLimit;
        MaximumOperatorsConsecutiveBeforeColonAndMisplacedExpressionsLimit =
            maximumOperatorsConsecutiveBeforeColonAndMisplacedExpressionsLimit;
        MaximumIdentifiersBeforeColonAfterMisplacedExpressionLimit =
            maximumIdentifiersBeforeColonAfterMisplacedExpressionLimit;
        MaximumOperatorsBeforeColonAfterMisplacedExpressionLimit =
            maximumOperatorsBeforeColonAfterMisplacedExpressionLimit;
        MaximumIdentifiersBeforeColonOverallLimit = maximumIdentifiersBeforeColonOverallLimit;
        MaximumOperatorsBeforeColonOverallLimit = maximumOperatorsBeforeColonOverallLimit;
        MaximumIdentifiersAfterColonBeforeExpressionsLimit = maximumIdentifiersAfterColonBeforeExpressionsLimit;
        MaximumOperatorsAfterColonBeforeExpressionsLimit = maximumOperatorsAfterColonBeforeExpressionsLimit;
        MaximumIdentifiersAfterColonAfterExpressionsLimit = maximumIdentifiersAfterColonAfterExpressionsLimit;
        MaximumOperatorsAfterColonAfterExpressionsLimit = maximumOperatorsAfterColonAfterExpressionsLimit;
        MaximumIdentifiersAfterColonOverallLimit = maximumIdentifiersAfterColonOverallLimit;
        MaximumOperatorsAfterColonOverallLimit = maximumOperatorsAfterColonOverallLimit;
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
