using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct Expressions
{
    public MaximumElementLimit TryOperatorsPrePrimaryExpressionLimit { get; }

    public MaximumElementLimit TryOperatorsOverallLimit { get; }

    public MaximumElementLimit TryOperatorsPostPrimaryExpressionLimit { get; }

    public MaximumElementLimit AwaitOperatorPrePrimaryExpressionLimit { get; }

    public MaximumElementLimit AwaitOperatorsOverallLimit { get; }

    public MaximumElementLimit AwaitOperatorPostPrimaryExpressionLimit { get; }

    public MaximumElementLimit MingledAwaitAndTryOperatorPrePrimaryExpressionLimit { get; }

    public MaximumElementLimit MingledAwaitAndTryOperatorOverallLimit { get; }

    public MaximumElementLimit MingledAwaitAndTryOperatorPostPrimaryExpressionLimit { get; }

    public bool AllowMissingPrefixExpression { get; }

    public MaximumElementLimit MaximumInfixExpressionsCountLimit { get; }

    public bool ConsiderTryOrAwaitAfterPrimaryExpressionAsPartOfSameExpressionIfOnSameLineUnlessFollowupPrefixExpressionOnSameLine { get; }

    public LocalWhitespacePolicies WhitespacePolicies { get; }

    public Expressions(MaximumElementLimit tryOperatorsPrePrimaryExpressionLimit, MaximumElementLimit tryOperatorsOverallLimit,
        MaximumElementLimit tryOperatorsPostPrimaryExpressionLimit, MaximumElementLimit awaitOperatorPrePrimaryExpressionLimit,
        MaximumElementLimit awaitOperatorsOverallLimit, MaximumElementLimit awaitOperatorPostPrimaryExpressionLimit,
        MaximumElementLimit mingledAwaitAndTryOperatorPrePrimaryExpressionLimit, MaximumElementLimit mingledAwaitAndTryOperatorOverallLimit,
        MaximumElementLimit mingledAwaitAndTryOperatorPostPrimaryExpressionLimit, bool allowMissingPrefixExpression,
        MaximumElementLimit maximumInfixExpressionsCountLimit,
        bool considerTryOrAwaitAfterPrimaryExpressionAsPartOfSameExpressionIfOnSameLineUnlessFollowupPrefixExpressionOnSameLine,
        LocalWhitespacePolicies whitespacePolicies
    )
    {
        CheckMaximumOperatorCount(tryOperatorsPrePrimaryExpressionLimit, "try operator", Location.Before, 1);
        CheckMaximumOperatorCount(tryOperatorsOverallLimit, "try operator", Location.Before, 1);
        CheckMaximumOperatorCount(tryOperatorsPostPrimaryExpressionLimit, "try operator", Location.After, 1);

        CheckMaximumOperatorCount(awaitOperatorPrePrimaryExpressionLimit, "await operator", Location.Before, 1);
        CheckMaximumOperatorCount(awaitOperatorsOverallLimit, "await operator", Location.Before, 1);
        CheckMaximumOperatorCount(awaitOperatorPostPrimaryExpressionLimit, "await operator", Location.After, 1);

        CheckMaximumOperatorCount(mingledAwaitAndTryOperatorPrePrimaryExpressionLimit, "mingled await and try operator", Location.Before, 1);
        CheckMaximumOperatorCount(mingledAwaitAndTryOperatorOverallLimit, "mingled await and try operator", Location.Before, 1);
        CheckMaximumOperatorCount(mingledAwaitAndTryOperatorPostPrimaryExpressionLimit, "mingled await and try operator", Location.After, 1);

        CheckMaximumOperatorCount(maximumInfixExpressionsCountLimit, "infix expression", Location.Irrelevant, 1);

        TryOperatorsPrePrimaryExpressionLimit = tryOperatorsPrePrimaryExpressionLimit;
        TryOperatorsOverallLimit = tryOperatorsOverallLimit;
        TryOperatorsPostPrimaryExpressionLimit = tryOperatorsPostPrimaryExpressionLimit;

        AwaitOperatorPrePrimaryExpressionLimit = awaitOperatorPrePrimaryExpressionLimit;
        AwaitOperatorsOverallLimit = awaitOperatorsOverallLimit;
        AwaitOperatorPostPrimaryExpressionLimit = awaitOperatorPostPrimaryExpressionLimit;

        MingledAwaitAndTryOperatorPrePrimaryExpressionLimit = mingledAwaitAndTryOperatorPrePrimaryExpressionLimit;
        MingledAwaitAndTryOperatorOverallLimit = mingledAwaitAndTryOperatorOverallLimit;
        MingledAwaitAndTryOperatorPostPrimaryExpressionLimit = mingledAwaitAndTryOperatorPostPrimaryExpressionLimit;

        AllowMissingPrefixExpression = allowMissingPrefixExpression;
        MaximumInfixExpressionsCountLimit = maximumInfixExpressionsCountLimit;
        
        ConsiderTryOrAwaitAfterPrimaryExpressionAsPartOfSameExpressionIfOnSameLineUnlessFollowupPrefixExpressionOnSameLine =
            considerTryOrAwaitAfterPrimaryExpressionAsPartOfSameExpressionIfOnSameLineUnlessFollowupPrefixExpressionOnSameLine;

        WhitespacePolicies = whitespacePolicies;
    }

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy tryToAwaitBeforePrimaryExpressionPolicy,
        WhitespacePolicy awaitToTryBeforePrimaryExpressionPolicy,
        WhitespacePolicy tryToTryBeforePrimaryExpressionPolicy,
        WhitespacePolicy awaitToAwaitBeforePrimaryExpressionPolicy,
        WhitespacePolicy triesBeforePrimaryExpressionOverallPolicy,
        WhitespacePolicy awaitsBeforePrimaryExpressionOverallPolicy,
        WhitespacePolicy triesAndAwaitsBeforePrimaryExpressionOverallPolicy,
        WhitespacePolicy triesAndAwaitsToPrefixOrInfixBeforePrimaryExpressionPolicy,
        WhitespacePolicy prefixToInfixPolicy,
        WhitespacePolicy infixToInfixPolicy,
        WhitespacePolicy infixToInfixOverallPolicy,
        WhitespacePolicy tryToAwaitAfterPrimaryExpressionPolicy,
        WhitespacePolicy awaitToTryAfterPrimaryExpressionPolicy,
        WhitespacePolicy tryToTryAfterPrimaryExpressionPolicy,
        WhitespacePolicy awaitToAwaitAfterPrimaryExpressionPolicy,
        WhitespacePolicy triesAfterPrimaryExpressionOverallPolicy,
        WhitespacePolicy awaitsAfterPrimaryExpressionOverallPolicy,
        WhitespacePolicy triesAndAwaitsAfterPrimaryExpressionOverallPolicy,
        WhitespacePolicy triesAndAwaitsToPrefixOrInfixAfterPrimaryExpressionPolicy)
    {
        public WhitespacePolicy TryToAwaitBeforePrimaryExpressionPolicy { get; } = tryToAwaitBeforePrimaryExpressionPolicy;

        public WhitespacePolicy AwaitToTryBeforePrimaryExpressionPolicy { get; } = awaitToTryBeforePrimaryExpressionPolicy;

        public WhitespacePolicy TryToTryBeforePrimaryExpressionPolicy { get; } = tryToTryBeforePrimaryExpressionPolicy;

        public WhitespacePolicy AwaitToAwaitBeforePrimaryExpressionPolicy { get; } = awaitToAwaitBeforePrimaryExpressionPolicy;

        public WhitespacePolicy TriesBeforePrimaryExpressionOverallPolicy { get; } = triesBeforePrimaryExpressionOverallPolicy;

        public WhitespacePolicy AwaitsBeforePrimaryExpressionOverallPolicy { get; } = awaitsBeforePrimaryExpressionOverallPolicy;

        public WhitespacePolicy TriesAndAwaitsBeforePrimaryExpressionOverallPolicy { get; } = triesAndAwaitsBeforePrimaryExpressionOverallPolicy;

        public WhitespacePolicy TriesAndAwaitsToPrefixOrInfixBeforePrimaryExpressionPolicy { get; } =
            triesAndAwaitsToPrefixOrInfixBeforePrimaryExpressionPolicy;

        public WhitespacePolicy PrefixToInfixPolicy { get; } = prefixToInfixPolicy;

        public WhitespacePolicy InfixToInfixPolicy { get; } = infixToInfixPolicy;

        public WhitespacePolicy InfixToInfixOverallPolicy { get; } = infixToInfixOverallPolicy;

        public WhitespacePolicy TryToAwaitAfterPrimaryExpressionPolicy { get; } = tryToAwaitAfterPrimaryExpressionPolicy;

        public WhitespacePolicy AwaitToTryAfterPrimaryExpressionPolicy { get; } = awaitToTryAfterPrimaryExpressionPolicy;

        public WhitespacePolicy TryToTryAfterPrimaryExpressionPolicy { get; } = tryToTryAfterPrimaryExpressionPolicy;

        public WhitespacePolicy AwaitToAwaitAfterPrimaryExpressionPolicy { get; } = awaitToAwaitAfterPrimaryExpressionPolicy;

        public WhitespacePolicy TriesAfterPrimaryExpressionOverallPolicy { get; } = triesAfterPrimaryExpressionOverallPolicy;

        public WhitespacePolicy AwaitsAfterPrimaryExpressionOverallPolicy { get; } = awaitsAfterPrimaryExpressionOverallPolicy;

        public WhitespacePolicy TriesAndAwaitsAfterPrimaryExpressionOverallPolicy { get; } = triesAndAwaitsAfterPrimaryExpressionOverallPolicy;

        public WhitespacePolicy TriesAndAwaitsToPrefixOrInfixAfterPrimaryExpressionPolicy { get; } =
            triesAndAwaitsToPrefixOrInfixAfterPrimaryExpressionPolicy;
    }
    
    private static string? CheckMaximumOperatorCount(MaximumElementLimit limit, string elementName, Location elementLocation, int minimum)
    {
        if (limit.IsInfiniteQuantityAllowed() || limit.MaximumAllowedAmountLimit >= minimum)
        {
            return null;
        }

        string message;
        if (limit.IsNotAllowed())
        {
            message = $"The limit of consecutive {elementName} in the operator must be at least {minimum} " +
                      $"to be valid but you disallowed the {elementName}s which is illegal";
        }
        else
        {
            message = $"The limit of consecutive {elementName} in the operator must be at least {minimum} " +
                      $"to be valid but you set the limit to {limit.MaximumAllowedAmountLimit} for {elementName}s which is illegal";
        }

        return message;
    }
    
    private enum Location
    {
        Irrelevant,
        Before,
        After
    }
}
