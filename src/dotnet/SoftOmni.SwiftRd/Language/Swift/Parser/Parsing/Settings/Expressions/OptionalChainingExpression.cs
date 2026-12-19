using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct OptionalChainingExpression(OptionalChainingExpression.LocalWhitespacePolicies whitespacePolicies)
{
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy postfixExpressionToQuestionMarkPolicy)
    {
        public WhitespacePolicy PostfixExpressionToQuestionMarkPolicy { get; } = postfixExpressionToQuestionMarkPolicy;
    }
}
