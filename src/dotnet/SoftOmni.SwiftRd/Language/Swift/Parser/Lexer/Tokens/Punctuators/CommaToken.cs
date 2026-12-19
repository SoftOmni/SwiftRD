using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class CommaToken : PunctuatorToken<Comma>
{
    internal CommaToken()
        : base(Comma.Value, SwiftTokens.CommaId, SwiftTokens.CommaIndex)
    { }
}
