using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class ExclamationMarkToken : PunctuatorToken<ExclamationMark>
{
    internal ExclamationMarkToken()
        : base(ExclamationMark.Value, SwiftTokens.ExclamationMarkId, SwiftTokens.ExclamationMarkIndex)
    { }
}
