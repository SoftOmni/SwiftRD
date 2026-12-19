using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct ParenthesizedExpressions(
    BracePolicy parenthesisPolicy,
    bool allowMissingExpression,
    ParenthesizedExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public BracePolicy ParenthesisPolicy { get; } = parenthesisPolicy;

    public bool AllowMissingExpression { get; } = allowMissingExpression;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;


    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy parenthesisToExpressionPolicy,
        WhitespacePolicy expressionToParenthesisPolicy,
        WhitespacePolicy parenthesisToParenthesisPolicy)
    {
        public WhitespacePolicy ParenthesisToExpressionPolicy { get; } = parenthesisToExpressionPolicy;

        public WhitespacePolicy ExpressionToParenthesisPolicy { get; } = expressionToParenthesisPolicy;

        public WhitespacePolicy ParenthesisToParenthesisPolicy { get; } = parenthesisToParenthesisPolicy;
    }
}
