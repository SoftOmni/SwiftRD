using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class SemicolonToken : PunctuatorToken<Semicolon>
{
    internal SemicolonToken()
        : base(Semicolon.Value, SwiftTokens.SemicolonId, SwiftTokens.SemicolonIndex)
    { }
}
