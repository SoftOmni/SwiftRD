using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class OpeningCurlyBraceToken : PunctuatorToken<OpeningCurlyBrace>
{
    internal OpeningCurlyBraceToken()
        : base(OpeningCurlyBrace.Value, SwiftTokens.LeftCurlyBraceId, SwiftTokens.LeftCurlyBracedIndex)
    { }
}
