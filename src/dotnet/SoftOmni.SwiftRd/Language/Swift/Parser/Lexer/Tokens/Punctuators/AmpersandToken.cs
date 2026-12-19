using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class AmpersandToken : PunctuatorToken<Ampersand>
{
    internal AmpersandToken()
        : base(Ampersand.Value, SwiftTokens.AmpersandId, SwiftTokens.AmpersandIndex)
    { }
}
