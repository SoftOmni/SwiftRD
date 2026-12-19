using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public class HashToken : PunctuatorToken<Hash>
{
    internal HashToken()
        : base(Hash.Value, SwiftTokens.HashId, SwiftTokens.HashIndex)
    { }
}
