using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class OpeningAngleBracketToken : PunctuatorToken<OpeningAngleBracket>
{
    internal OpeningAngleBracketToken()
        : base(OpeningAngleBracket.Value, SwiftTokens.LeftAngleBracketId, SwiftTokens.LeftAngleBracketIndex)
    { }
}
