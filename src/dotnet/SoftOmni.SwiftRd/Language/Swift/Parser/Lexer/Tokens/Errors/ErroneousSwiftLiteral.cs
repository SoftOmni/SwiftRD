namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Errors;

public abstract class ErroneousSwiftLiteral(string tokenId, int index)
    : ErroneousToken(tokenId, index);

public abstract class ErroneousTokenLiteralBacker<TValue>(TValue valueOfContents, string value, string message, int index)
    : BackingErroneousToken(value, message, index)
{
    public TValue ValueOfContents { get; } = valueOfContents;
}