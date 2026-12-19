using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct ConditionalOperatorExpression(
    bool allowMissingExpressionInConditionalOperator,
    ConditionalOperatorExpression.LocalWhitespacePolicies whitespacePolicies)
{
    public bool AllowMissingExpressionInConditionalOperator { get; } = allowMissingExpressionInConditionalOperator;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy preToQuestionMarkPolicy,
        WhitespacePolicy questionMarkToExpressionPolicy,
        WhitespacePolicy expressionToColonPolicy,
        WhitespacePolicy questionMarkToColonDirectPolicy,
        WhitespacePolicy questionMarkToColonOverallPolicy,
        WhitespacePolicy colonToNextElementPolicy)
    {
        public WhitespacePolicy PreToQuestionMarkPolicy { get; } = preToQuestionMarkPolicy;

        public WhitespacePolicy QuestionMarkToExpressionPolicy { get; } = questionMarkToExpressionPolicy;

        public WhitespacePolicy ExpressionToColonPolicy { get; } = expressionToColonPolicy;

        public WhitespacePolicy QuestionMarkToColonDirectPolicy { get; } = questionMarkToColonDirectPolicy;

        public WhitespacePolicy QuestionMarkToColonOverallPolicy { get; } = questionMarkToColonOverallPolicy;

        public WhitespacePolicy ColonToNextElementPolicy { get; } = colonToNextElementPolicy;
    }
}
