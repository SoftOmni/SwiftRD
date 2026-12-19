using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class EqualsToken : PunctuatorToken<Equal>
{
    internal EqualsToken()
        : base(Equal.Value, SwiftTokens.EqualsId, SwiftTokens.EqualsIndex)
    { }
}
