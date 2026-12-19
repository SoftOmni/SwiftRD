using System.Collections.Generic;
using System.Numerics;
using ExtendedNumerics;
using JetBrains.ReSharper.Psi.Parsing;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Errors;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Literals;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;

public class LexerState
{
    public int TokenStart { get; internal set; } = 0;

    public int TokenEnd { get; internal set; } = 0;

    public TokenNodeType? TokenNodeType { get; internal set; } = null;

    public TokenNodeType? PreviousTokenNodeType { get; internal set; } = null;

    public int CommentLevel { get; internal set; } = 0;

    public Stack<(int token, int tokenStart, int tokenEnd)> StringLiteralsTypesStacks { get; internal set; } = [];

    public Stack<(int token, int tokenStart, int tokenEnd)> MultilineStringLiteralTypesStacks { get; internal set; } = [];

    public Stack<int> IsInMultilinePairSearch { get; internal set; } = [];

    public Stack<int> IsInSimplePairSearch { get; internal set; } = [];

    public Stack<int> IsInInterpolation { get; internal set; } = [];

    public SwiftLexer.StringLiteralPosition IsInStringLiteral { get; internal set; } = SwiftLexer.StringLiteralPosition.OutOfStringLiteral;

    public SwiftLexerSettings.ThreeQuotesSetting? ThreeQuotesSettingInEffect { get; internal set; } = null;

    public SwiftLexerSettings.FourQuotesSetting? FourQuotesSettingInEffect { get; internal set; } = null;

    public SwiftLexerSettings.FiveQuotesSetting? FiveQuotesSettingInEffect { get; internal set; } = null;

    public bool NextDotOperatorShouldBePostfix { get; internal set; } = false;

    public uint LexerStateEx { get; internal set; } = 0;

    public int EOFPos { get; internal set; } = 0;

    public int LexemIndent { get; internal set; } = 0;

    public BigInteger IntegerBackingLiteralTokenValue { get; internal set; } = BigInteger.Zero;

    public string IntegerBackingLiteralTokenStringValue { get; internal set; } = string.Empty;

    public IntegerRepresentation IntegerRepresentation { get; internal set; } = IntegerRepresentation.Decimal;

    public BigDecimal FloatingPointBackingLiteralTokenValue { get; internal set; } = BigDecimal.Zero;

    public string FloatingPointBackingLiteralTokenStringValue { get; internal set; } = string.Empty;

    public FloatingPointRepresentation FloatingPointRepresentation { get; internal set; } = FloatingPointRepresentation.Decimal;

    public BackingErroneousFloatingPointLiteralToken.ErrorCase ErroneousFloatingPointBackingErrorCase { get; internal set; } =
        BackingErroneousFloatingPointLiteralToken.ErrorCase.DecimalPartMissingDecimal;

    public LexerState()
    { }

    public LexerState Clone()
    {
        LexerState clone = new()
        {
            TokenStart = TokenStart,
            TokenEnd = TokenEnd,
            TokenNodeType = TokenNodeType,
            PreviousTokenNodeType = PreviousTokenNodeType,
            CommentLevel = CommentLevel,
            IsInStringLiteral = IsInStringLiteral,
            ThreeQuotesSettingInEffect = ThreeQuotesSettingInEffect,
            FourQuotesSettingInEffect = FourQuotesSettingInEffect,
            FiveQuotesSettingInEffect = FiveQuotesSettingInEffect,
            NextDotOperatorShouldBePostfix = NextDotOperatorShouldBePostfix,
            LexerStateEx = LexerStateEx,
            EOFPos = EOFPos,
            LexemIndent = LexemIndent,
            IntegerBackingLiteralTokenValue = IntegerBackingLiteralTokenValue,
            IntegerBackingLiteralTokenStringValue = IntegerBackingLiteralTokenStringValue,
            IntegerRepresentation = IntegerRepresentation,
            FloatingPointBackingLiteralTokenValue = FloatingPointBackingLiteralTokenValue,
            FloatingPointBackingLiteralTokenStringValue = FloatingPointBackingLiteralTokenStringValue,
            FloatingPointRepresentation = FloatingPointRepresentation,
            ErroneousFloatingPointBackingErrorCase = ErroneousFloatingPointBackingErrorCase
        };

        foreach ((int token, int tokenStart, int tokenEnd) stringLiteralData in StringLiteralsTypesStacks)
        {
            clone.StringLiteralsTypesStacks.Push(stringLiteralData);
        }

        foreach ((int token, int tokenStart, int tokenEnd) multilineStringLiteralData in MultilineStringLiteralTypesStacks)
        {
            clone.MultilineStringLiteralTypesStacks.Push(multilineStringLiteralData);
        }

        foreach (int multilineStartIndex in IsInMultilinePairSearch)
        {
            clone.IsInMultilinePairSearch.Push(multilineStartIndex);
        }

        foreach (int simpleStartIndex in IsInSimplePairSearch)
        {
            clone.IsInSimplePairSearch.Push(simpleStartIndex);
        }

        foreach (int interpolationStartIndex in IsInInterpolation)
        {
            clone.IsInInterpolation.Push(interpolationStartIndex);
        }

        return clone;
    }
}
