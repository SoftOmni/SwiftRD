using System.Numerics;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Errors;

public class ErroneousIntegerLiteralToken() : ErroneousSwiftLiteral(SwiftTokens.ErroneousIntegerLiteralId, SwiftTokens.ErroneousIntegerLiteralIndex);

public class BackingErroneousIntegerLiteralToken(
    BigInteger valueOfContents,
    string value,
    BackingErroneousIntegerLiteralToken.ErrorCase errorCase) : ErroneousTokenLiteralBacker<BigInteger>(valueOfContents,
    value, errorCase.ToMessage(), SwiftTokens.ErroneousIntegerLiteralIndex)
{
    public enum ErrorCase;
}

public static class ErroneousIntegerLiteralTokenExtensions
{
    public static string ToMessage(this BackingErroneousIntegerLiteralToken.ErrorCase token)
    {
        return token switch
        {
            _ => string.Empty
        };
    }
}
