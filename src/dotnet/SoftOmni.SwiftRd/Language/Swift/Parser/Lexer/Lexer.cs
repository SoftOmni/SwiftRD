using System;
using System.Collections.Generic;
using System.Numerics;
using ExtendedNumerics;
using JetBrains.ReSharper.Psi.Parsing;
using JetBrains.Text;
using JetBrains.Util;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Errors;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Literals;

// ReSharper disable RedundantDefaultMemberInitializer

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;

public partial class SwiftLexer : IIncrementalLexer
{
    public SwiftLexer(IBuffer buffer)
        : this(buffer, buffer.Length)
    { }

    public SwiftLexer(IBuffer buffer, int eofPos)
    {
        Console.WriteLine("");
        Buffer = buffer;

        CurrentPosition = 0;
            
        TokenType = null;
        TokenStart = 0;
        TokenEnd = 0;

        EOFPos = eofPos;

        IntegerBackingLiteralToken = new IntegerBackingLiteralToken(BigInteger.Zero, ZeroString);
        FloatingPointBackingLiteralToken = new FloatingPointLiteralTokenBaker(BigDecimal.Zero, ZeroString + ".0");
        ErroneousFloatingPointBackingErrorCase = BackingErroneousFloatingPointLiteralToken.ErrorCase.DecimalPartMissingDecimal;
    }

    public void Start()
    {
        Start(0, Buffer.Length, 0);
    }

    // ReSharper disable once CognitiveComplexity
    public void Start(int startOffset, int endOffset, uint state)
    {
        throw new NotImplementedException();
    }

    // ReSharper disable once CognitiveComplexity
    public void Advance()
    {
        if (TokenEnd == EOFPos)
        {
            PreviousTokenType = TokenType;
            TokenType = SwiftTokens.EndOfFileToken;
            TokenStart = EOFPos;
            TokenEnd = EOFPos;
            return;
        }

        PreviousTokenType = TokenType;
        if (IsInBlockComment)
        {
            AdvanceMultLineComment();
            return;
        }

        if (ThreeQuotesSettingInEffect is not null)
        {
            LexContinuationOfThreeQuotesSystem();
            return;
        }

        if (FourQuotesSettingInEffect is not null)
        {
            LexContinuationOfFourQuotesSystem();
            return;
        }

        if (FiveQuotesSettingInEffect is not null)
        {
            LexContinuationOfFiveQuotesSystem();
            return;
        }

        char firstChar = Buffer[TokenEnd];

        if (firstChar == Dot)
        {
            LexDot();
            return;
        }

        if (IsInStringLiteral is StringLiteralPosition.InSimpleStringLiteral
                or StringLiteralPosition.InMultiLineStringLiteral
            && firstChar == Backslash)
        {
            LexEscape();
            return;
        }

        NextDotOperatorShouldBePostfix = false;

        switch (firstChar)
        {
            case '\u0009': // \t (tab)
            case '\u0020': // \u0020 (space)
                LexWhitespace();
                return;
            case '\u000A': // \n (line feed)
            case '\u000D': // \r (carriage return)
                LexLineBreak();
                return;
            case '/': // / (forward slash)
                LexSlash();
                return;
            case '=': // = (equal)
            case '+': // + (plus)
            case '*': // * (star)
            case '%': // % (modulo)
            case '<': // < (less than)
            case '>': // > (greater than)
            case '&': // & (and)
            case '|': // | (or)
            case '^': // ^ (xor)
            case '~': // ~ (bitwise not)
                LexOperator();
                return;
            case '#': // # (hash)
            case '"': // " (double quote)
                LexStringLiteralStart();
                return;
            case '-': // - (dash)
                LexDash();
                return;
            case '?':
                LexQuestionMark();
                return;
            case '!':
                LexExclamationMark();
                return;
            case '@':
            case '`':
            case ':':
            case ',':
            case '.':
            case '{':
            case '(':
            case '[':
            case '}':
            case ')':
            case ']':
            case ';':
                LexPunctuators();
                return;
        }

        if (firstChar.IsOperatorHead())
        {
            LexOperator();
            return;
        }

        if (firstChar.IsIdentifierHead())
        {
            LexIdentifierOrKeyword();
            return;
        }

        // This means this is an invalid char
        LexInvalidToken();
    }

    public object CurrentPosition { get; set; }

    public TokenNodeType? TokenType { get; private set; }

    public TokenNodeType? PreviousTokenType { get; private set; }

    public int TokenStart { get; private set; }

    public int TokenEnd { get; private set; }

    public int TokenLength => TokenEnd - TokenStart;

    public IBuffer Buffer { get; private set; }

    public int CommentLevel { get; private set; }

    public Stack<(int token, int tokenStart, int tokenEnd)> StringLiteralsTypesStacks { get; private set; } = new();

    public Stack<(int token, int tokenStart, int tokenEnd)> MultilineStringLiteralTypesStacks { get; private set; } =
        new();

    public Stack<int> IsInMultilinePairSearch { get; private set; } = new();

    public Stack<int> IsInSimplePairSearch { get; private set; } = new();

    public Stack<int> IsInInterpolation { get; private set; } = new();

    public StringLiteralPosition IsInStringLiteral { get; private set; } = StringLiteralPosition.OutOfStringLiteral;

    public SwiftLexerSettings.ThreeQuotesSetting? ThreeQuotesSettingInEffect { get; private set; } = null;

    public SwiftLexerSettings.FourQuotesSetting? FourQuotesSettingInEffect { get; private set; } = null;

    public SwiftLexerSettings.FiveQuotesSetting? FiveQuotesSettingInEffect { get; private set; } = null;

    public bool NextDotOperatorShouldBePostfix { get; private set; } = false;

    public uint LexerStateEx { get; private set; }

    // ReSharper disable once AutoPropertyCanBeMadeGetOnly.Local
    public int EOFPos { get; private set; }

    public int LexemIndent { get; private set; }

    public bool IsInBlockComment => CommentLevel > 0;

    private void LexSlash()
    {
        TokenStart = TokenEnd;

        TokenEnd++;
        if (TokenEnd == EOFPos || Buffer[TokenEnd] is not '/' and not '*')
        {
            // This means we have a single '/' character so this is not a comment but an operator
            TokenEnd--;
            LexOperator();
            return;
        }


        if (Buffer[TokenEnd] == '/')
        {
            TokenEnd++;
            LexSingleLineComment();
            return;
        }

        TokenEnd++;
        TokenType = SwiftTokens.BlockCommentStartToken;
        LexerStateEx = 1;
        CommentLevel++;
    }

    private void LexInvalidToken()
    {
        TokenStart = TokenEnd;
        TokenEnd++;

        TokenType = SwiftTokens.InvalidToken;
    }

    private string GetCurrentText()
    {
        return Buffer.GetText(new TextRange(TokenStart, TokenEnd));
    }

    public enum StringLiteralPosition
    {
        OutOfStringLiteral,
        InSimpleStringLiteral,
        InSurroundedSimpleStringLiteral,
        InMultiLineStringLiteral,
        InSurroundedMultiLineStringLiteral,
    }

    private LexerState SavedState { get; } = new();

    public LexerState SaveState()
    {
        SavePositionState();
        SavedState.CommentLevel = CommentLevel;
        SavedState.IsInStringLiteral = IsInStringLiteral;
        SavedState.ThreeQuotesSettingInEffect = ThreeQuotesSettingInEffect;
        SavedState.FourQuotesSettingInEffect = FourQuotesSettingInEffect;
        SavedState.FiveQuotesSettingInEffect = FiveQuotesSettingInEffect;
        SavedState.NextDotOperatorShouldBePostfix = NextDotOperatorShouldBePostfix;
        SavedState.LexerStateEx = LexerStateEx;
        SavedState.LexemIndent = LexemIndent;
        SavedState.EOFPos = EOFPos;

        SavedState.StringLiteralsTypesStacks.Clear();
        foreach ((int token, int tokenStart, int tokenEnd) stringLiteralType in StringLiteralsTypesStacks)
        {
            SavedState.StringLiteralsTypesStacks.Push(stringLiteralType);
        }
        
        SavedState.MultilineStringLiteralTypesStacks.Clear();
        foreach ((int token, int tokenStart, int tokenEnd) multilineStringLiteralType in MultilineStringLiteralTypesStacks)
        {
            SavedState.StringLiteralsTypesStacks.Push(multilineStringLiteralType);
        }
        
        SavedState.IsInMultilinePairSearch.Clear();
        foreach (int matchingPairIndex in IsInMultilinePairSearch)
        {
            SavedState.IsInMultilinePairSearch.Push(matchingPairIndex);
        }
        
        SavedState.IsInSimplePairSearch.Clear();
        foreach (int matchingPairIndex in IsInSimplePairSearch)
        {
            SavedState.IsInSimplePairSearch.Push(matchingPairIndex);
        }
        
        SavedState.IsInInterpolation.Clear();
        foreach (int matchingPairIndex in IsInInterpolation)
        {
            SavedState.IsInInterpolation.Push(matchingPairIndex);
        }

        SavedState.IntegerBackingLiteralTokenValue = IntegerBackingLiteralToken.ValueOfContents;
        SavedState.IntegerBackingLiteralTokenStringValue = IntegerBackingLiteralToken.Value;
        SavedState.IntegerRepresentation = IntegerBackingLiteralToken.Representation;

        SavedState.FloatingPointBackingLiteralTokenValue = FloatingPointBackingLiteralToken.ValueOfContents;
        SavedState.FloatingPointBackingLiteralTokenStringValue = FloatingPointBackingLiteralToken.Value;
        SavedState.FloatingPointRepresentation = FloatingPointBackingLiteralToken.Representation;

        SavedState.ErroneousFloatingPointBackingErrorCase = ErroneousFloatingPointBackingErrorCase;
        return SavedState.Clone();
    }

    public void SavePositionState()
    {
        SavedState.TokenStart = TokenStart;
        SavedState.TokenEnd = TokenEnd;
        SavedState.TokenNodeType = TokenType;
        SavedState.PreviousTokenNodeType = TokenType;
    }

    public void RestoreSavedState()
    {
        RestoreSavedState(SavedState);
    }

    public void RestoreSavedState(LexerState savedState)
    {
        RestoreSavedPositionState(savedState);
        CommentLevel = savedState.CommentLevel;
        IsInStringLiteral = savedState.IsInStringLiteral;
        ThreeQuotesSettingInEffect = savedState.ThreeQuotesSettingInEffect;
        FourQuotesSettingInEffect = savedState.FourQuotesSettingInEffect;
        FiveQuotesSettingInEffect = savedState.FiveQuotesSettingInEffect;
        NextDotOperatorShouldBePostfix = savedState.NextDotOperatorShouldBePostfix;
        LexerStateEx = savedState.LexerStateEx;
        LexemIndent = savedState.LexemIndent;
        EOFPos = savedState.EOFPos;
        
        StringLiteralsTypesStacks.Clear();
        foreach ((int token, int tokenStart, int tokenEnd) stringLiteralType in savedState.StringLiteralsTypesStacks)
        {
            StringLiteralsTypesStacks.Push(stringLiteralType);
        }
        
        MultilineStringLiteralTypesStacks.Clear();
        foreach ((int token, int tokenStart, int tokenEnd) multilineStringLiteralType in savedState.MultilineStringLiteralTypesStacks)
        {
            StringLiteralsTypesStacks.Push(multilineStringLiteralType);
        }
        
        IsInMultilinePairSearch.Clear();
        foreach (int matchingPairIndex in savedState.IsInMultilinePairSearch)
        {
            IsInMultilinePairSearch.Push(matchingPairIndex);
        }
        
        IsInSimplePairSearch.Clear();
        foreach (int matchingPairIndex in savedState.IsInSimplePairSearch)
        {
            IsInSimplePairSearch.Push(matchingPairIndex);
        }
        
        IsInInterpolation.Clear();
        foreach (int matchingPairIndex in savedState.IsInInterpolation)
        {
            IsInInterpolation.Push(matchingPairIndex);
        }

        IntegerBackingLiteralToken.ValueOfContents = savedState.IntegerBackingLiteralTokenValue;
        IntegerBackingLiteralToken.Value = savedState.IntegerBackingLiteralTokenStringValue;
        IntegerBackingLiteralToken.Representation = savedState.IntegerRepresentation;

        FloatingPointBackingLiteralToken.ValueOfContents = savedState.FloatingPointBackingLiteralTokenValue;
        FloatingPointBackingLiteralToken.Value = savedState.FloatingPointBackingLiteralTokenStringValue;
        FloatingPointBackingLiteralToken.Representation = savedState.FloatingPointRepresentation;

        ErroneousFloatingPointBackingErrorCase = savedState.ErroneousFloatingPointBackingErrorCase;
    }

    public void RestoreSavedPositionState()
    {
        RestoreSavedPositionState(SavedState);
    }

    public void RestoreSavedPositionState(LexerState savedState)
    {
        TokenStart = savedState.TokenStart;
        TokenEnd = savedState.TokenEnd;
        TokenType = savedState.TokenNodeType;
        PreviousTokenType = savedState.PreviousTokenNodeType;
    }
}

internal static partial class SwiftLexerExtensions
{
    public static void AddUnicodeRange(this HashSet<char> set, char start, char end, bool inclusive = false)
    {
        for (char c = start; c < end; c++)
        {
            set.Add(c);
        }

        if (inclusive)
        {
            set.Add(end);
        }
    }

    public static void AddElements(this HashSet<char> set, params char[] chars)
    {
        foreach (char c in chars)
        {
            set.Add(c);
        }
    }
}