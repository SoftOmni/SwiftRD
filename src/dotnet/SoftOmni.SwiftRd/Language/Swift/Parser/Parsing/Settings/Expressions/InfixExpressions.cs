using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct InfixExpressions(
    bool allowMissingPrefixExpression,
    bool allowMissingAssignmentOrConditionalExpression,
    Expressions expressionsSettings,
    ConditionalOperatorExpression conditionalOperatorExpressionSettings,
    TypeCastingOperatorExpressions typeCastingOperatorExpressionSettings)
{
    // we allow few changes as otherwise this would too much sense and risk us losing the sense of what is going and fundamental structure
    public bool AllowMissingPrefixExpression { get; } = allowMissingPrefixExpression;

    public bool AllowMissingAssignmentOrConditionalExpression { get; } = allowMissingAssignmentOrConditionalExpression;

    public Expressions ExpressionsSettings { get; } = expressionsSettings;

    public ConditionalOperatorExpression ConditionalOperatorExpressionSettings { get; } = conditionalOperatorExpressionSettings;

    public TypeCastingOperatorExpressions TypeCastingOperatorExpressionSettings { get; } = typeCastingOperatorExpressionSettings;

    public readonly struct LocalWhitespacePolicies(
        InfixExpressions infixExpressionsSettings,
        WhitespacePolicy preToEqualsPolicy,
        WhitespacePolicy equalsToPostElementPolicy)
    {
        private readonly InfixExpressions _infixExpressionsSettings = infixExpressionsSettings;
        
        public Expressions.LocalWhitespacePolicies ExpressionLocalWhitespacePolicies => _infixExpressionsSettings.ExpressionsSettings.WhitespacePolicies;

        public ConditionalOperatorExpression.LocalWhitespacePolicies ConditionalOperatorExpressionLocalWhitespacePolicies =>
            _infixExpressionsSettings.ConditionalOperatorExpressionSettings.WhitespacePolicies;

        public TypeCastingOperatorExpressions.LocalWhitespacePolicies TypeCastingOperatorExpressionSettings =>
            _infixExpressionsSettings.TypeCastingOperatorExpressionSettings.WhitespacePolicies;

        public WhitespacePolicy PreToEqualsPolicy { get; } = preToEqualsPolicy;

        public WhitespacePolicy EqualsToPostElementPolicy { get; } = equalsToPostElementPolicy;
    }
}
