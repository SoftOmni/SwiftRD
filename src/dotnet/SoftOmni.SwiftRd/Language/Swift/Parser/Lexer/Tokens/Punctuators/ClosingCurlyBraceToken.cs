using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class ClosingCurlyBraceToken : PunctuatorToken<ClosingCurlyBrace>
{
    internal ClosingCurlyBraceToken()
        : base(ClosingCurlyBrace.Value, SwiftTokens.RightCurlyBraceId, SwiftTokens.RightCurlyBracedIndex)
    { }
}
