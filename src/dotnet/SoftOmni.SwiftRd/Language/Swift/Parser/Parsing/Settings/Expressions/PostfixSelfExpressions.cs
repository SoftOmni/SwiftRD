using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct PostfixSelfExpressions(PostfixSelfExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy postfixExpressionToSelfPolicy)
    {
        public WhitespacePolicy PostfixExpressionToSelfPolicy { get; } = postfixExpressionToSelfPolicy;
    }
}
