using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class AtToken : PunctuatorToken<At>
{
    internal AtToken()
        : base(At.Value, SwiftTokens.AtId, SwiftTokens.AtIndex)
    { }
}
