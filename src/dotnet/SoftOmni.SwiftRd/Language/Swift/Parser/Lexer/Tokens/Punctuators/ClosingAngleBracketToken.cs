using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class ClosingAngleBracketToken : PunctuatorToken<ClosingAngleBracket>
{
    internal ClosingAngleBracketToken()
        : base(ClosingAngleBracket.Value, SwiftTokens.RightAngleBracketId, SwiftTokens.RightAngleBracketIndex)
    { }
}
