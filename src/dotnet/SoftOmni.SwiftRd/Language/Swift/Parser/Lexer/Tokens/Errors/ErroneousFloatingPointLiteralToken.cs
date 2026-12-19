using System;
using ExtendedNumerics;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Literals;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Errors;

public class ErroneousFloatingPointLiteralToken()
    : ErroneousSwiftLiteral(SwiftTokens.ErroneousFloatingPointLiteralId, SwiftTokens.ErroneousFloatingPointLiteralIndex)
{
    public override bool IsConstantLiteral => true;
}

public class BackingErroneousFloatingPointLiteralToken(
    BackingErroneousFloatingPointLiteralToken.ErrorCase errorCase,
    BigDecimal valueOfContents,
    string value,
    FloatingPointRepresentation representation = FloatingPointRepresentation.Decimal
) : ErroneousTokenLiteralBacker<BigDecimal>(valueOfContents, value, errorCase.ToMessage(),
    SwiftTokens.ErroneousFloatingPointLiteralIndex)
{
    public const string DecimalPartMissingMessageDecimalError = "You put a dot but if a dot is present, " +
                                                                "at least one decimal digit must follow it";

    public const string DecimalPartMissingMessageHexadecimalError = "You put a dot but if a dot is present, " +
                                                                    "at least one hexadecimal digit must follow it";
    
    public const string ExponentValueMissingMessageDecimalError = "You put an exponent but if an exponent is present, " +
                                                                  "at least one decimal digit must follow it, possibly after " +
                                                                  "a single plus or minus sign";
    
    public const string ExponentValueMissingMessageHexadecimalError = "You put an exponent but if an exponent is present, " +
                                                                      "at least one hexadecimal digit must follow it, possibly after " +
                                                                      "a single plus or minus sign";

    public FloatingPointRepresentation Representation { get; internal set; } = representation;
    
    public enum ErrorCase
    {
        DecimalPartMissingDecimal,
        DecimalPartMissingHexadecimal,
        ExponentValueMissingDecimal,
        ExponentValueMissingHexadecimal,
    }
}

public static class ErroneousFloatingPointLiteralProblemExtensions
{
    public static string ToMessage(this BackingErroneousFloatingPointLiteralToken.ErrorCase errorCase)
    {
        return errorCase switch
        {
            BackingErroneousFloatingPointLiteralToken.ErrorCase.DecimalPartMissingDecimal =>
                BackingErroneousFloatingPointLiteralToken.DecimalPartMissingMessageDecimalError,
            BackingErroneousFloatingPointLiteralToken.ErrorCase.DecimalPartMissingHexadecimal =>
                BackingErroneousFloatingPointLiteralToken.DecimalPartMissingMessageHexadecimalError,
            BackingErroneousFloatingPointLiteralToken.ErrorCase.ExponentValueMissingDecimal =>
                BackingErroneousFloatingPointLiteralToken.ExponentValueMissingMessageDecimalError,
            BackingErroneousFloatingPointLiteralToken.ErrorCase.ExponentValueMissingHexadecimal =>
                BackingErroneousFloatingPointLiteralToken.ExponentValueMissingMessageHexadecimalError,
            _ => throw new ArgumentOutOfRangeException(nameof(errorCase), errorCase, null)
        };
    }
}