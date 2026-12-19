using System;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct PostfixExpressions
{
    public PostfixExpressions(MaximumElementLimit maximumConsecutivePostfixOperators,
        PrimaryExpressions primaryExpressions, FunctionCalls functionCalls,
        ExplicitMemberExpressions initializerExpressions, ExplicitMemberExpressions explicitMemberExpressions,
        PostfixSelfExpressions postfixSelfExpressions, SubscriptExpressions subscriptExpressions,
        ForcedValueExpressions forcedValueExpressions, OptionalChainingExpression optionalChainingExpression,
        LocalWhitespacePolicies whitespacePolicies)
    {
        string? errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(maximumConsecutivePostfixOperators,
                "consecutive postfix operator", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(maximumConsecutivePostfixOperators));
        }

        MaximumConsecutivePostfixOperators = maximumConsecutivePostfixOperators;
        PrimaryExpressions = primaryExpressions;
        FunctionCalls = functionCalls;
        InitializerExpressions = initializerExpressions;
        ExplicitMemberExpressions = explicitMemberExpressions;
        PostfixSelfExpressions = postfixSelfExpressions;
        SubscriptExpressions = subscriptExpressions;
        ForcedValueExpressions = forcedValueExpressions;
        OptionalChainingExpression = optionalChainingExpression;
        WhitespacePolicies = whitespacePolicies;
    }

    public MaximumElementLimit MaximumConsecutivePostfixOperators { get; }

    public PrimaryExpressions PrimaryExpressions { get; }

    public FunctionCalls FunctionCalls { get; }

    public ExplicitMemberExpressions InitializerExpressions { get; }

    public ExplicitMemberExpressions ExplicitMemberExpressions { get; }

    public PostfixSelfExpressions PostfixSelfExpressions { get; }

    public SubscriptExpressions SubscriptExpressions { get; }

    public ForcedValueExpressions ForcedValueExpressions { get; }

    public OptionalChainingExpression OptionalChainingExpression { get; }

    public LocalWhitespacePolicies WhitespacePolicies { get; }

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy expressionToPostfixOperatorPolicy,
        WhitespacePolicy postfixOperatorToPostfixOperatorPolicy)
    {
        public WhitespacePolicy ExpressionToPostfixOperatorPolicy { get; } = expressionToPostfixOperatorPolicy;

        public WhitespacePolicy PostfixOperatorToPostfixOperatorPolicy { get; } =
            postfixOperatorToPostfixOperatorPolicy;
    }
}