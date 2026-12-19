using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class QuestionMarkToken : PunctuatorToken<QuestionMark>
{
    internal QuestionMarkToken()
        : base(QuestionMark.Value, SwiftTokens.QuestionMarkId, SwiftTokens.QuestionMarkIndex)
    { }
}
