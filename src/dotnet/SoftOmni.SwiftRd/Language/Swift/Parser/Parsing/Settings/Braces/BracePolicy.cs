using System.Collections.Generic;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Base;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;

public readonly struct BracePolicy(BraceEntrySettings entrySettings, BraceExitSettings exitSettings)
{
    public BraceEntrySettings EntrySettings { get; } = entrySettings;

    public BraceExitSettings ExitSettings { get; } = exitSettings;

    public static BracePolicy Default()
    {
        return new BracePolicy(BraceEntrySettings.Default(), BraceExitSettings.Default());
    }
}

// TODO: take into account nested brace policies including ones with mismatched sets (like attributes)

public readonly struct BraceEntrySettings(
    BraceEntrySettings.NormalBraceConstructValidity normalBraceConstructValidityPolicy,
    BraceEntrySettings.AcceptancePolicy openingSquareBracketPolicy,
    BraceEntrySettings.AcceptancePolicy openingCurlyBracePolicy,
    BraceEntrySettings.AcceptancePolicy openingAngleBracketPolicy,
    BraceEntrySettings.MisplacedSyntaxElementEntryPolicy misplacedElementEntryPolicy,
    WhitespacePolicy misplacedElementEntryWhitespacePolicy,
    BraceEntrySettings.MisplacedClosingBraceEntryPolicy misplacedClosingParenthesisPolicy,
    WhitespacePolicy misplacedClosingParenthesisWhitespacePolicy,
    BraceEntrySettings.MisplacedClosingBraceEntryPolicy misplacedClosingSquareBracketPolicy,
    WhitespacePolicy misplacedClosingSquareBracketWhitespacePolicy,
    BraceEntrySettings.MisplacedClosingBraceEntryPolicy misplacedClosingCurlyBracketPolicy,
    WhitespacePolicy misplacedClosingCurlyBracketWhitespacePolicy,
    BraceEntrySettings.MisplacedClosingBraceEntryPolicy misplacedClosingAngleBracketPolicy,
    WhitespacePolicy misplacedClosingAngleBracketWhitespacePolicy,
    bool considerSinglePunctuatorAsMisplaced,
    bool considerIndefinitePeriodsAsMisplaced,
    bool considerSingleSemicolonAsMisplaced,
    bool enterOnlyIfExitIsParenthesized)
{
    public NormalBraceConstructValidity NormalBraceConstructValidityPolicy { get; } =
        normalBraceConstructValidityPolicy;

    public AcceptancePolicy OpeningSquareBracketPolicy { get; } = openingSquareBracketPolicy;

    public AcceptancePolicy OpeningCurlyBracePolicy { get; } = openingCurlyBracePolicy;

    public AcceptancePolicy OpeningAngleBracketPolicy { get; } = openingAngleBracketPolicy;

    public MisplacedSyntaxElementEntryPolicy MisplacedElementEntryPolicy { get; } = misplacedElementEntryPolicy;

    public WhitespacePolicy MisplacedElementEntryWhitespacePolicy { get; } = misplacedElementEntryWhitespacePolicy;

    public MisplacedClosingBraceEntryPolicy MisplacedClosingParenthesisPolicy { get; } =
        misplacedClosingParenthesisPolicy;

    public WhitespacePolicy MisplacedClosingParenthesisWhitespacePolicy { get; } =
        misplacedClosingParenthesisWhitespacePolicy;

    public MisplacedClosingBraceEntryPolicy MisplacedClosingSquareBracketPolicy { get; } =
        misplacedClosingSquareBracketPolicy;

    public WhitespacePolicy MisplacedClosingSquareBracketWhitespacePolicy { get; } =
        misplacedClosingSquareBracketWhitespacePolicy;

    public MisplacedClosingBraceEntryPolicy MisplacedClosingCurlyBracketPolicy { get; } =
        misplacedClosingCurlyBracketPolicy;

    public WhitespacePolicy MisplacedClosingCurlyBracketWhitespacePolicy { get; } =
        misplacedClosingCurlyBracketWhitespacePolicy;

    public MisplacedClosingBraceEntryPolicy MisplacedClosingAngleBracketPolicy { get; } =
        misplacedClosingAngleBracketPolicy;

    public WhitespacePolicy MisplacedClosingAngleBracketWhitespacePolicy { get; } =
        misplacedClosingAngleBracketWhitespacePolicy;

    public bool ConsiderSinglePunctuatorAsMisplaced { get; } = considerSinglePunctuatorAsMisplaced;

    public bool ConsiderIndefinitePeriodsAsMisplaced { get; } = considerIndefinitePeriodsAsMisplaced;

    public bool ConsiderSingleSemicolonAsMisplaced { get; } = considerSingleSemicolonAsMisplaced;

    public bool EnterOnlyIfExitIsParenthesize { get; } = enterOnlyIfExitIsParenthesized;

    public enum AcceptancePolicy
    {
        Never,
        Always,
        OnlyIfCouldNotBeInterpretedAsOtherRequiredConstructBecauseMissingSyntaxElement
    }

    public enum MisplacedSyntaxElementEntryPolicy
    {
        AcceptIfStrictlyCorrectOpeningBraceImmediatelyFollows,
        AcceptIfStrictlyCorrectOpeningBraceFollowsAfterWhitespacePolicy,
        AcceptIfAcceptedOpeningBraceImmediatelyFollows,
        AcceptIfAcceptedOpeningBraceFollowsAfterWhitespacePolicy,
        NeverAcceptAndStopImmediately
    }

    public enum MisplacedClosingBraceEntryPolicy
    {
        AcceptIfStrictlyCorrectOpeningBraceImmediatelyFollows,
        AcceptIfStrictlyCorrectOpeningBraceFollowsAfterWhitespacePolicy,
        AcceptIfAcceptedOpeningBraceImmediatelyFollows,
        AcceptIfAcceptedOpeningBraceFollowsAfterWhitespacePolicy,
        NeverAcceptAndStopImmediately,
        AcceptAsClosingBraceToElement
    }

    public enum NormalBraceConstructValidity
    {
        EnterOnlyIfValidContents,
        EnterIfToleratedContents
    }

    public static BraceEntrySettings Default()
    {
        WhitespacePolicy misplacedElementWhitespacePolicy = new WhitespacePolicy(
            maxToleratedNewLines: MaximumElementLimit.CreateNotAllowedValue(),
            maxToleratedSpaces: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
            maxToleratedTabs: MaximumElementLimit.CreateNotAllowedValue(),
            maxToleratedCombinedSpacesAndTabs: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
            tabToSpaceRatioForCombinedCalculations: 4, maxToleratedSpacesPerLine: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(), 
            maxToleratedTabsPerLine: MaximumElementLimit.CreateInfiniteQuantityAllowedValue());
        
        return new BraceEntrySettings(NormalBraceConstructValidity.EnterIfToleratedContents,
            AcceptancePolicy.OnlyIfCouldNotBeInterpretedAsOtherRequiredConstructBecauseMissingSyntaxElement,
            AcceptancePolicy.OnlyIfCouldNotBeInterpretedAsOtherRequiredConstructBecauseMissingSyntaxElement,
            AcceptancePolicy.OnlyIfCouldNotBeInterpretedAsOtherRequiredConstructBecauseMissingSyntaxElement,
            MisplacedSyntaxElementEntryPolicy.AcceptIfAcceptedOpeningBraceImmediatelyFollows,
            misplacedElementWhitespacePolicy,
            MisplacedClosingBraceEntryPolicy.AcceptIfAcceptedOpeningBraceImmediatelyFollows,
            misplacedElementWhitespacePolicy,
            MisplacedClosingBraceEntryPolicy.AcceptIfAcceptedOpeningBraceImmediatelyFollows,
            misplacedElementWhitespacePolicy,
            MisplacedClosingBraceEntryPolicy.AcceptIfAcceptedOpeningBraceImmediatelyFollows,
            misplacedElementWhitespacePolicy,
            MisplacedClosingBraceEntryPolicy.AcceptIfAcceptedOpeningBraceImmediatelyFollows,
            misplacedElementWhitespacePolicy, true,
            true, false, false);
    }
}

public readonly struct BraceExitSettings(
    WhitespacePolicy overallWhitespacePolicy,
    WhitespacePolicy incorrectElementWhitespaceSpacersPolicy,
    WhitespacePolicy correctElementLeftWhitespaceSpacerPolicy,
    WhitespacePolicy correctElementRightWhitespaceSpacerPolicy,
    MaximumElementLimit maximumAllowedForbiddenElements,
    bool newTopLevelDeclarationModifierCausesImmediateExit,
    bool newDeclarationsCauseImmediateExit,
    bool newStatementsCauseImmediateExit,
    bool newExpressionsCauseImmediateExit,
    HashSet<PunctuatorToken> punctuatorsCausingImmediateExit,
    HashSet<SwiftTokenNodeType> tokensCausingImmediateExit,
    BraceExitSettings.ExitStrictlyCorrectClosingBrace exitStrictlyCorrectClosingBracePolicy)
{
    public const int NoTolerance = MaximumElementLimit.NoTolerance;

    public const int InfiniteQuantityTolerated = MaximumElementLimit.InfiniteQuantityTolerated;

    public WhitespacePolicy OverallWhitespacePolicy { get; } = overallWhitespacePolicy;

    public WhitespacePolicy IncorrectElementWhitespaceSpacersPolicy { get; } = incorrectElementWhitespaceSpacersPolicy;

    public WhitespacePolicy CorrectElementLeftWhitespaceSpacerPolicy { get; } =
        correctElementLeftWhitespaceSpacerPolicy;

    public WhitespacePolicy CorrectElementRightWhitespaceSpacerPolicy { get; } =
        correctElementRightWhitespaceSpacerPolicy;

    public MaximumElementLimit MaximumAllowedForbiddenElements { get; } = maximumAllowedForbiddenElements;

    public bool NewTopLevelDeclarationModifierCausesImmediateExit { get; } =
        newTopLevelDeclarationModifierCausesImmediateExit;

    public bool NewDeclarationsCauseImmediateExit { get; } = newDeclarationsCauseImmediateExit;

    public bool NewStatementsCauseImmediateExit { get; } = newStatementsCauseImmediateExit;

    public bool NewExpressionsCauseImmediateExit { get; } = newExpressionsCauseImmediateExit;

    public HashSet<PunctuatorToken> PunctuatorsCausingImmediateExit { get; } = punctuatorsCausingImmediateExit;

    public HashSet<SwiftTokenNodeType> TokensCausingImmediateExit { get; } = tokensCausingImmediateExit;

    public ExitStrictlyCorrectClosingBrace ExitStrictlyCorrectClosingBracePolicy { get; } =
        exitStrictlyCorrectClosingBracePolicy;

    public enum ExitStrictlyCorrectClosingBrace
    {
        MustMatch,
        MustBeStrictlyCorrectClosingBrace,
        MustMatchOrBeStrictlyCorrectClosingBrace
    }

    public static BraceExitSettings Default()
    {
        WhitespacePolicy overallPolicy = new WhitespacePolicy(
            maxToleratedNewLines: MaximumElementLimit.CreateAllowedValue(1), 
            maxToleratedSpaces: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
            maxToleratedTabs: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
            maxToleratedCombinedSpacesAndTabs: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
            tabToSpaceRatioForCombinedCalculations: 4, maxToleratedSpacesPerLine: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(), 
            maxToleratedTabsPerLine: MaximumElementLimit.CreateInfiniteQuantityAllowedValue());
        
        WhitespacePolicy noSpecificRestrictionWhitespacePolicy =
            new WhitespacePolicy(
                maxToleratedNewLines: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(), 
                maxToleratedSpaces: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
                maxToleratedTabs: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
                maxToleratedCombinedSpacesAndTabs: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
                tabToSpaceRatioForCombinedCalculations: 4, maxToleratedSpacesPerLine: MaximumElementLimit.CreateInfiniteQuantityAllowedValue(), 
                maxToleratedTabsPerLine: MaximumElementLimit.CreateInfiniteQuantityAllowedValue());
        
        // TODO
        return new BraceExitSettings(
            overallPolicy,
            noSpecificRestrictionWhitespacePolicy,
            noSpecificRestrictionWhitespacePolicy,
            noSpecificRestrictionWhitespacePolicy,
            MaximumElementLimit.CreateInfiniteQuantityAllowedValue(),
            true,
            true,
            true,
            true,
            [],
            [],
            ExitStrictlyCorrectClosingBrace.MustMatchOrBeStrictlyCorrectClosingBrace
        );
    }
}
