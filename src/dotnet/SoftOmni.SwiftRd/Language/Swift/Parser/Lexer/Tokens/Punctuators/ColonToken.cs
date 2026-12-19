using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class ColonToken : PunctuatorToken<Colon>
{
    internal ColonToken()
        : base(Colon.Value, SwiftTokens.ColonId, SwiftTokens.ColonIndex)
    { }
}
