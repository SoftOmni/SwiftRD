using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Base;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Literals;

public abstract class SwiftLiteral(string tokenId, int index)
    : SwiftTokenNodeType(tokenId, index);

public abstract class TokenLiteralBacker<TValue>(TValue valueOfContents, string value, int index)
    : BackerToken(value, index)
{
    public TValue ValueOfContents { get; internal set; } = valueOfContents;
}
