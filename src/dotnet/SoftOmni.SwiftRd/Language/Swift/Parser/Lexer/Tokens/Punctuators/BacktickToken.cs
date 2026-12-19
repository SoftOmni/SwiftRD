using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class BacktickToken : PunctuatorToken<Backtick>
{
    internal BacktickToken()
        : base(Backtick.Value, SwiftTokens.BacktickId, SwiftTokens.BacktickIndex)
    { }
}
