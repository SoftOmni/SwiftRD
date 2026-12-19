using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class ClosingParenthesisToken : PunctuatorToken<ClosingParenthesis>
{
    internal ClosingParenthesisToken()
        : base(ClosingParenthesis.Value, SwiftTokens.RightParenthesisId, SwiftTokens.RightParenthesisIndex)
    { }
}
