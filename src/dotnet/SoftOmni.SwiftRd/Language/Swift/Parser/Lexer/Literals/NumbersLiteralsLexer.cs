using System;
using System.Numerics;
using ExtendedNumerics;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Base;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Errors;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Literals;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;

public partial class SwiftLexer
{
    private const string ZeroString = "0";

    public IntegerBackingLiteralToken IntegerBackingLiteralToken { get; }
    
    public FloatingPointLiteralTokenBaker FloatingPointBackingLiteralToken { get; }

    public BackingErroneousFloatingPointLiteralToken.ErrorCase ErroneousFloatingPointBackingErrorCase { get; private set; }
    
    private void LexNumberLiteral()
    {
        const char zeroChar = '0';

        const char binaryPrefix = 'b';
        const char octalPrefix = 'o';
        const char hexadecimalPrefix = 'x';

        TokenStart = TokenEnd;

        if (Buffer[TokenStart] != zeroChar)
        {
            LexDecimalNumberLiteral();
            return;
        }

        TokenEnd++;
        if (TokenEnd == EOFPos)
        {
            TokenType = SwiftTokens.IntegerLiteralToken;
            SetZero();
            
            return;
        }

        char directorCharacter = Buffer[TokenEnd];
        TokenEnd++;

        switch (directorCharacter)
        {
            case binaryPrefix:
                LexBinary();
                return;
            case octalPrefix:
                LexOctal();
                return;
            case hexadecimalPrefix:
                LexHexadecimalNumberLiteral();
                return;
            case '0':
            case '1':
            case '2':
            case '3':
            case '4':
            case '5':
            case '6':
            case '7':
            case '8':
            case '9':
                TokenEnd = TokenStart;
                LexDecimalNumberLiteral();
                return;
            default:
                TokenEnd = TokenStart + 1;
                TokenType = SwiftTokens.IntegerLiteralToken;

                SetZero();
                return;
        }
    }

    private void LexDecimalNumberLiteral()
    {
        LexUndecidedNumberLiteral(new BigInteger(10), c => c.IsDecimalLiteralCharacter(),
            c => c.ConvertDecimalCharToValue(), c => c.IsFloatingPointE(),
            (value, valueString) => SetBackingValue(value, valueString),
            c => c.ConvertDecimalCharToValue(), DecimalExponentiation, new BigInteger(10), new BigDecimal(0.1),
            SwiftTokens.IntegerLiteralToken, FloatingPointRepresentation.Decimal,
            BackingErroneousFloatingPointLiteralToken.ErrorCase.DecimalPartMissingDecimal,
            BackingErroneousFloatingPointLiteralToken.ErrorCase.ExponentValueMissingDecimal);
        return;

        BigDecimal DecimalExponentiation(BigDecimal value, BigInteger exponentValue, bool isNegative)
        {
            if (isNegative)
                exponentValue = -exponentValue;

            value = BigDecimal.Pow(value, exponentValue);
            return value;
        }
    }

    private void LexHexadecimalNumberLiteral()
    {
        LexUndecidedNumberLiteral(new BigInteger(16), c => c.IsHexadecimalLiteralCharacter(),
            c => c.ConvertHexadecimalCharToValue(), c => c.IsFloatingPointP(),
            (value, valueString) => SetBackingValue(value, valueString, IntegerRepresentation.Hexadecimal), 
            c => c.ConvertDecimalCharToValue(),
            HexadecimalExponentiation, new BigInteger(10), new BigDecimal(0.0625),
            SwiftTokens.IntegerLiteralToken,
            FloatingPointRepresentation.Hexadecimal,
            BackingErroneousFloatingPointLiteralToken.ErrorCase.DecimalPartMissingHexadecimal,
            BackingErroneousFloatingPointLiteralToken.ErrorCase.ExponentValueMissingHexadecimal);
        return;

        BigDecimal HexadecimalExponentiation(BigDecimal value, BigInteger exponentValue, bool isNegative)
        {
            BigDecimal exponent = isNegative
                ? BigDecimal.Pow(new BigDecimal(2), -exponentValue)
                : BigDecimal.Pow(new BigDecimal(2), exponentValue);

            return value * exponent;
        }
    }

    private void LexBinary()
    {
        LexUndecidedIntegerLiteral(2, c => c.IsBinaryLiteralCharacter(),
            c => c.ConvertBinaryCharToValue(),
            (value, valueAsString) => SetBackingValue(value, valueAsString, IntegerRepresentation.Binary));
    }

    private void LexOctal()
    {
        LexUndecidedIntegerLiteral(8, c => c.IsOctalLiteralCharacter(),
            c => c.ConvertOctalCharToValue(),
            (value, valueAsString) => SetBackingValue(value, valueAsString, IntegerRepresentation.Octal));
    }

    // ReSharper disable once CognitiveComplexity
    private void LexFloatingPoint(BigInteger mainValue, Func<char, bool> isDigit,
        Func<char, bool> isExponent, Func<char, int> digitValueBase, Func<char, int> digitValueExponent,
        Func<BigDecimal, BigInteger, bool, BigDecimal> exponentiation,
        BigInteger exponentRadix,
        BigDecimal fractionalPartMultiplier,
        FloatingPointRepresentation representation,
        BackingErroneousFloatingPointLiteralToken.ErrorCase decimalPartMissing,
        BackingErroneousFloatingPointLiteralToken.ErrorCase exponentValueMissing)
    {
        BigDecimal value = new(mainValue);

        if (Buffer[TokenEnd] == Dot)
        {
            TokenEnd++;
        }

        if (TokenEnd == EOFPos || !isDigit(Buffer[TokenEnd]))
        {
            string valueAsString = GetCurrentText();
            
            TokenType = SwiftTokens.ErroneousFloatingPointLiteralToken;
            SetErroneousBackingValue(decimalPartMissing, value, valueAsString, representation);
            return;
        }

        BigDecimal fractionalPart = new(BigInteger.Zero);
        BigDecimal currentMultiplier = fractionalPartMultiplier;

        TokenEnd++;
        while (TokenEnd < EOFPos && isDigit(Buffer[TokenEnd]))
        {
            if (Buffer[TokenEnd] != Underscore)
            {
                fractionalPart += digitValueBase(Buffer[TokenEnd]) * currentMultiplier;
                currentMultiplier *= fractionalPartMultiplier;
            }

            TokenEnd++;
        }

        value += fractionalPart;
        if (TokenEnd == EOFPos || !isExponent(Buffer[TokenEnd]))
        {
            string valueAsString = GetCurrentText();
            
            TokenType = SwiftTokens.FloatingPointLiteralToken;
            SetBackingValue(value, valueAsString);
            return;
        }

        TokenEnd++;
        if (TokenEnd == EOFPos)
        {
            string valueAsString = GetCurrentText();

            TokenType = SwiftTokens.ErroneousFloatingPointLiteralToken;
            SetErroneousBackingValue(exponentValueMissing, value, valueAsString, representation);
            return;
        }

        bool isNegative = Buffer[TokenEnd] == Dash;
        if (Buffer[TokenEnd] == Plus || Buffer[TokenEnd] == Dash)
        {
            TokenEnd++;
        }

        if (TokenEnd == EOFPos || (!isDigit(Buffer[TokenEnd]) && Buffer[TokenEnd] != Underscore))
        {
            string valueAsString = GetCurrentText();

            TokenType = SwiftTokens.ErroneousFloatingPointLiteralToken;
            SetErroneousBackingValue(exponentValueMissing, value, valueAsString, representation);
            return;
        }

        TokenEnd++;
        BigInteger exponentValue = BigInteger.Zero;

        while (TokenEnd < EOFPos && !isDigit(Buffer[TokenEnd]))
        {
            if (Buffer[TokenEnd] != Underscore)
            {
                exponentValue += digitValueExponent(Buffer[TokenEnd]);
                exponentValue *= exponentRadix;
            }
        }

        string fullValue = GetCurrentText();
        value = exponentiation(value, exponentValue, isNegative);
        TokenType = SwiftTokens.FloatingPointLiteralToken;
        
        SetBackingValue(value, fullValue, representation);
    }

    private void LexUndecidedIntegerLiteral(int radix, Func<char, bool> isDigit, Func<char, int> digitValue,
        Action<BigInteger, string> backerTypeSetter)
    {
        BigInteger value = BigInteger.Zero;

        while (TokenEnd < EOFPos && isDigit(Buffer[TokenEnd]))
        {
            if (Buffer[TokenEnd] != Underscore)
            {
                value *= radix;
                value += digitValue(Buffer[TokenEnd]);
            }

            TokenEnd++;
        }

        string valueString = GetCurrentText();

        TokenType = SwiftTokens.IntegerLiteralToken;
        backerTypeSetter(value, valueString);
    }

    private void LexUndecidedNumberLiteral(BigInteger radix, Func<char, bool> isDigit,
        Func<char, int> digitValue, Func<char, bool> isExponent,
        Action<BigInteger, string> backerTokenSetter, Func<char, int> digitValueExponent,
        Func<BigDecimal, BigInteger, bool, BigDecimal> exponentiation,
        BigInteger exponentRadix,
        BigDecimal fractionalPartMultiplier,
        SwiftTokenNodeType integerTokenType,
        FloatingPointRepresentation representation,
        BackingErroneousFloatingPointLiteralToken.ErrorCase decimalPartMissing,
        BackingErroneousFloatingPointLiteralToken.ErrorCase exponentValueMissing)
    {
        BigInteger value = BigInteger.Zero;

        while (TokenEnd < EOFPos && isDigit(Buffer[TokenEnd]))
        {
            if (Buffer[TokenEnd] != Underscore)
            {
                value *= radix;
                value += digitValue(Buffer[TokenEnd]);
            }

            TokenEnd++;
        }

        string valueString = GetCurrentText();
        if (TokenEnd == EOFPos)
        {
            TokenType = integerTokenType;
            backerTokenSetter(value, valueString);
            
            return;
        }

        if (Buffer[TokenEnd] == Dot || isExponent(Buffer[TokenEnd]))
        {
            LexFloatingPoint(value, isDigit, isExponent, digitValue, digitValueExponent, exponentiation, exponentRadix,
                fractionalPartMultiplier, representation, decimalPartMissing, exponentValueMissing);
        }

        TokenType = integerTokenType;
        backerTokenSetter(value, valueString);
    }

    private void SetZero()
    {
        IntegerBackingLiteralToken.ValueOfContents = BigInteger.Zero;
        IntegerBackingLiteralToken.Value = ZeroString;
        IntegerBackingLiteralToken.Representation = IntegerRepresentation.Decimal;
    }

    private void SetBackingValue(BigInteger valueOfContents, string value, IntegerRepresentation representation = IntegerRepresentation.Decimal)
    {
        IntegerBackingLiteralToken.ValueOfContents = valueOfContents;
        IntegerBackingLiteralToken.Value = value;
        IntegerBackingLiteralToken.Representation = representation;
    }

    private void SetBackingValue(BigDecimal valueOfContents, string value, FloatingPointRepresentation representation = FloatingPointRepresentation.Decimal)
    {
        FloatingPointBackingLiteralToken.ValueOfContents = valueOfContents;
        FloatingPointBackingLiteralToken.Value = value;
        FloatingPointBackingLiteralToken.Representation = representation;
    }

    private void SetErroneousBackingValue(BackingErroneousFloatingPointLiteralToken.ErrorCase errorCase, BigDecimal valueOfContents, string value,
        FloatingPointRepresentation representation = FloatingPointRepresentation.Decimal)
    {
        SetBackingValue(valueOfContents, value, representation);
        ErroneousFloatingPointBackingErrorCase = errorCase;
    }
}

internal static partial class SwiftLexerExtensions
{
    public static bool IsBinaryLiteralCharacter(this char c)
    {
        return c is '0' or '1' or SwiftLexer.Underscore;
    }

    public static bool IsOctalLiteralCharacter(this char c)
    {
        return c.IsBinaryLiteralCharacter() || c is '2' or '3' or '4' or '5' or '6' or '7';
    }

    public static bool IsDecimalLiteralCharacter(this char c)
    {
        return c.IsOctalLiteralCharacter() || c is '8' or '9';
    }

    public static bool IsHexadecimalLiteralCharacter(this char c)
    {
        return c.IsDecimalLiteralCharacter() ||
               c is 'a' or 'b' or 'c' or 'd' or 'e' or 'f' or 'A' or 'B' or 'C' or 'D' or 'E' or 'F';
    }

    public static bool IsFloatingPointE(this char c)
    {
        const char eLowercase = 'e';
        const char eUppercase = 'E';

        return c is eLowercase or eUppercase;
    }

    public static bool IsFloatingPointP(this char c)
    {
        const char pLowercase = 'p';
        const char pUppercase = 'P';

        return c is pLowercase or pUppercase;
    }

    public static int ConvertBinaryCharToValue(this char c)
    {
        return c - '0';
    }

    public static int ConvertOctalCharToValue(this char c)
    {
        return c - '0';
    }

    public static int ConvertDecimalCharToValue(this char c)
    {
        return c - '0';
    }

    public static int ConvertHexadecimalCharToValue(this char c)
    {
        return c switch
        {
            <= '9' => c - '0',
            <= 'F' => c - 'A' + 10,
            <= 'f' => c - 'a' + 10,
            _ => throw new ArgumentOutOfRangeException(nameof(c), c, "Invalid hexadecimal character")
        };
    }
}