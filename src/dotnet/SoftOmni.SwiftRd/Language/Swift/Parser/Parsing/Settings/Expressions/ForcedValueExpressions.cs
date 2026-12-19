using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct ForcedValueExpressions(ForcedValueExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy postfixExpressionToExclamationMarkPolicy)
    {
        public WhitespacePolicy PostfixExpressionToExclamationMarkPolicy { get; } = postfixExpressionToExclamationMarkPolicy;
    }
}
