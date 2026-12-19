using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class OpeningSquareBracketToken : PunctuatorToken<OpeningSquareBracket>
{
    internal OpeningSquareBracketToken()
        : base(OpeningSquareBracket.Value, SwiftTokens.LeftSquareBracketId, SwiftTokens.LeftSquareBracketIndex)
    { }
}
