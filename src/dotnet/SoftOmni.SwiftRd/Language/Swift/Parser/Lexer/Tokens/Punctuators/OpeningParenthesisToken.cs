using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class OpeningParenthesisToken : PunctuatorToken<OpeningParenthesis>
{
    internal OpeningParenthesisToken()
        : base(OpeningParenthesis.Value, SwiftTokens.LeftParenthesisId, SwiftTokens.LeftParenthesisIndex)
    { }
}
