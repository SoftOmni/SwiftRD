using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class ArrowToken : PunctuatorToken<Arrow>
{
    internal ArrowToken()
        : base(Arrow.Value, SwiftTokens.ArrowId, SwiftTokens.ArrowIndex)
    { }
}
