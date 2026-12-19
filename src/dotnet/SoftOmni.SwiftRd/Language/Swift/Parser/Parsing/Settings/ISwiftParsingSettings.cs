namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings;

public interface ISwiftParsingSettings
{
    public Attributes.Attributes Attributes { get; }
    
    public Declarations.Declarations Declarations { get; }
    
    public Statements.Statements Statements { get; }
    
    public Expressions.Expressions Expressions { get; }
    
    public Types.Types Types { get; }
    
    enum GenericsClauseUnendedBehavior
    {
        ConsiderTypeWithoutCommaBePart,
        ConsiderTypeWithoutPrecedingCommaToBeExcluded,
        ConsiderTypeWithoutPrecedingCommaToBeExcludedUnlessFollowedByOtherType
    }

    enum GenericsClauseDoubleTypesWithoutComma
    {
        ConsiderBothPartOfGenericsClause,
        ConsiderFirstToBePartOfGenericsClause,
        ConsiderNoneToBePartOfGenericsClause
    }

    enum TrailingWhitespaceAfterElementPolicy
    {
        IncludeAsChildOfElement,
        IncludeAsSiblingOfElement
    }

    enum ConsiderDisjointedThroughWhitespaceElementsTheSameIfCannotMatchConceptForSecondElement
    {
        ConsiderSameWrongElement,
        ConsiderTwoDifferentConcepts
    }

    enum UnsuitableOperatorBehavior
    {
        InterruptOverallElementIncludingEnclosingListIfPresent,
        InterruptOverallElementNotIncludingEnclosingListIfPresent,
        ContinueNormally
    }

    enum OptionalQuestionMarkInGenericArgumentClauseInTypeIdentifier
    {
        TreatAsOptional,
        TreatAsUnsuitableOperator
    }

    enum ParenthesisBracketAcceptedVariants
    {
        AcceptsParenthesisOnly,
        AcceptsBracketsAndBracesAndParenthesis,
    }

    public readonly struct AttributeParsingEndSettings(AttributeParsingEndSettings.AcceptedEnd acceptedEnd,
        bool stopIfDetectedOtherConstructEvenIfUnterminated)
    {
        public enum AcceptedEnd
        {
            Matching,
            OnlyParenthesis,
            MatchingOrParenthesisIfWouldBeMatch
        }

        public AcceptedEnd AcceptedEndPolicy { get; } = acceptedEnd;

        public bool StopIfDetectedOtherConstructEvenIfUnterminated { get; } = stopIfDetectedOtherConstructEvenIfUnterminated;
    }

    GenericsClauseUnendedBehavior GetGenericsClauseUnendedBehavior { get; }

    GenericsClauseDoubleTypesWithoutComma GetGenericsClauseDoubleTypesWithoutComma { get; }

    TrailingWhitespaceAfterElementPolicy GetTrailingWhitespaceAfterElementPolicy { get; }

    ConsiderDisjointedThroughWhitespaceElementsTheSameIfCannotMatchConceptForSecondElement GetConsiderDisjointedThroughWhitespaceElementsPolicy
    {
        get;
    }

    UnsuitableOperatorBehavior GetCompletelyUnsuitableOperatorBehavior { get; }

    UnsuitableOperatorBehavior GetSameTypeUnsuitableOperatorBehavior { get; }

    UnsuitableOperatorBehavior GetSameOperatorWrongTypeUnsuitableOperatorBehavior { get; }

    OptionalQuestionMarkInGenericArgumentClauseInTypeIdentifier GetOptionalQuestionMarkInGenericArgumentClauseInTypeIdentifierPolicy { get; }

    Attributes.Attributes.AttributeParsingAcceptedMalformedEntryPoints GetAttributeParsingAcceptedMalformedEntryPointsPolicy { get; }
    
    AttributeParsingEndSettings GetAttributeParsingEndSettingsPolicy { get; }
    
    ParenthesisBracketAcceptedVariants GetDeclarationModifierAcceptedStartPolicy { get; }
    
    public readonly struct DeclarationModifiersParsingAcceptedMalformedEntryPoints(
        bool acceptIncorrectFollowupIfToleratedByEntrySetting,
        bool includeMalformedClosingBraceIfNoAcceptedFollowup,
        bool acceptIncorrectClosingBraceIfNoAcceptedFollowup,
        bool acceptsClosingParenthesis,
        bool acceptsClosingSquareBracket,
        bool acceptsClosingCurlyBrace,
        bool acceptsExtraPunctuators,
        bool acceptsSemicolons)
    {
        public bool AcceptIncorrectFollowupIfToleratedByEntrySetting { get; } = acceptIncorrectFollowupIfToleratedByEntrySetting;

        public bool IncludeMalformedClosingBraceIfNoAcceptedFollowup { get; } = includeMalformedClosingBraceIfNoAcceptedFollowup;

        public bool AcceptIncorrectClosingBraceIfNoAcceptedFollowup { get; } = acceptIncorrectClosingBraceIfNoAcceptedFollowup;

        public bool AcceptsClosingParenthesis { get; } = acceptsClosingParenthesis;

        public bool AcceptsClosingSquareBracket { get; } = acceptsClosingSquareBracket;

        public bool AcceptsClosingCurlyBrace { get; } = acceptsClosingCurlyBrace;

        public bool AcceptsExtraPunctuators { get; } = acceptsExtraPunctuators;

        public bool AcceptSemicolons { get; } = acceptsSemicolons;

        public DeclarationModifiersParsingAcceptedMalformedEntryPoints(bool acceptIncorrectFollowupIfToleratedByEntrySetting,
            bool includeMalformedClosingBraceIfNoAcceptedFollowup, bool acceptIncorrectClosingBraceIfNoAcceptedFollowup,
            bool acceptsClosingParenthesis, bool acceptsClosingSquareBracketAndCurlyBrace, bool acceptsExtraPunctuators, bool acceptsSemicolons)
            : this(acceptIncorrectFollowupIfToleratedByEntrySetting, includeMalformedClosingBraceIfNoAcceptedFollowup,
                acceptIncorrectClosingBraceIfNoAcceptedFollowup, acceptsClosingParenthesis, acceptsClosingSquareBracketAndCurlyBrace,
                acceptsClosingSquareBracketAndCurlyBrace, acceptsExtraPunctuators, acceptsSemicolons)
        { }
    }

    public static class SettingsChecks
    {
        internal static string? CheckMaximumOperatorCount(MaximumElementLimit limit, string elementName, int minimum)
        {
            if (limit.IsInfiniteQuantityAllowed() || limit.MaximumAllowedAmountLimit >= minimum)
            {
                return null;
            }

            string message;
            if (limit.IsNotAllowed())
            {
                message = $"The limit of consecutive {elementName} in the operator must be at least {minimum} " +
                          $"to be valid but you disallowed the {elementName}s which is illegal";
            }
            else
            {
                message = $"The limit of consecutive {elementName} in the operator must be at least {minimum} " +
                          $"to be valid but you set the limit to {limit.MaximumAllowedAmountLimit} for {elementName}s which is illegal";
            }

            return message;
        }
    }
}

