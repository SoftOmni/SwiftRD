using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct SubscriptExpressions(
    BracePolicy functionCallArgumentListBracesPolicies,
    SubscriptExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public BracePolicy FunctionCallArgumentListBracesPolicies { get; } = functionCallArgumentListBracesPolicies;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy expressionToBracePolicy)
    {
        public WhitespacePolicy ExpressionToBracePolicy { get; } = expressionToBracePolicy;
    }
}
