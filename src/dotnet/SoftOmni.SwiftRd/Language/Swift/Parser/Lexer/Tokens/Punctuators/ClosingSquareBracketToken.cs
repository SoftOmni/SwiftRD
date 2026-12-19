using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class ClosingSquareBracketToken : PunctuatorToken<ClosingSquareBracket>
{
    internal ClosingSquareBracketToken()
        : base(ClosingSquareBracket.Value, SwiftTokens.RightSquareBracketId, SwiftTokens.RightSquareBracketIndex)
    { }
}
