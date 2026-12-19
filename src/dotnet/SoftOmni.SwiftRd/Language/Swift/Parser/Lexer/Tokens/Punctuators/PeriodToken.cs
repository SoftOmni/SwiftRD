using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class PeriodToken : PunctuatorToken<Period>
{
    internal PeriodToken()
        : base(Period.Value, SwiftTokens.PeriodId, SwiftTokens.PeriodIndex)
    { }
}
