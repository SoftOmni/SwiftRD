using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct Functions(
    Functions.WhitespacePolicies whitespacePolicies,
    MismatchedAttributeAndDeclarationModifiers mismatchedAttributeAndDeclarationModifiersPolicy,
    Functions.IncorrectResultAndThrowClauses incorrectMismatchedResultAndThrowClauses,
    bool allowMissingNameOrOperator,
    bool treatMultipleIdentifiersAsGenericParameters,
    bool allowMissingFuncKeyword,
    bool allowMissingBothFuncKeywordAndNameOrOperator,
    MaximumElementLimit maximumNameOperatorLimit,
    MaximumElementLimit maximumNameLimit,
    MaximumElementLimit maximumOperatorLimit,
    bool closingBraceIsParameterListIfUnbalanced,
    bool allowMissingCommasInParameterLists,
    BracePolicy parameterListBracePolicies,
    MaximumElementLimit maximumResultTypesAllowed,
    Functions.MultipleResultTypeBehavior multipleResultTypePolicy,
    Functions.NoResultTypeArrowWithTypeBehavior noResultTypeArrowWithTypePolicy,
    MaximumElementLimit maximumParameterIdentifierLimit)
{
    public WhitespacePolicies WhitespacePolicy { get; } = whitespacePolicies;

    public MismatchedAttributeAndDeclarationModifiers MismatchedAttributeAndDeclarationModifiersPolicyPolicy { get; } = mismatchedAttributeAndDeclarationModifiersPolicy;

    public IncorrectResultAndThrowClauses IncorrectMismatchedResultAndThrowClauses { get; } = incorrectMismatchedResultAndThrowClauses; // TODO: Make me an enum, probably want more granularity

    public bool AllowMissingNameOrOperator { get; } = allowMissingNameOrOperator;

    public bool AllowMissingFuncKeyword { get; } = allowMissingFuncKeyword;

    public bool AllowMissingBothFuncKeywordAndNameOrOperator { get; } = allowMissingBothFuncKeywordAndNameOrOperator;

    public bool TreatMultipleIdentifiersAsGenericParameters { get; } = treatMultipleIdentifiersAsGenericParameters;

    public MaximumElementLimit MaximumNameOperatorLimit { get; } = maximumNameOperatorLimit;

    public MaximumElementLimit MaximumNameLimit { get; } = maximumNameLimit;

    public MaximumElementLimit MaximumOperatorLimit { get; } = maximumOperatorLimit;

    public bool ClosingBraceIsParameterListIfUnbalanced { get; } = closingBraceIsParameterListIfUnbalanced;

    public bool AllowMissingCommasInParameterLists { get; } = allowMissingCommasInParameterLists;

    public BracePolicy ParameterListBracePolicies { get; } = parameterListBracePolicies;

    public MaximumElementLimit MaximumResultTypesAllowed { get; } = maximumResultTypesAllowed;

    public MultipleResultTypeBehavior MultipleResultTypePolicy { get; } = multipleResultTypePolicy;

    public NoResultTypeArrowWithTypeBehavior NoResultTypeArrowWithTypePolicy { get; } = noResultTypeArrowWithTypePolicy;

    public MaximumElementLimit MaximumParameterIdentifierLimit { get; } = maximumParameterIdentifierLimit;

    public readonly struct WhitespacePolicies(
        WhitespacePolicy preFuncKeywordSectionIndividual,
        WhitespacePolicy preFuncKeywordSectionOverall,
        WhitespacePolicy functionHeadFunctionNameOrOperator,
        WhitespacePolicy functionNameOrOperatorToGenericsOrParameters,
        WhitespacePolicy parameterIdentifierToParameterSeparator,
        WhitespacePolicy parameterSeparatorToParameterIdentifier,
        WhitespacePolicy parameterIdentifierToParameterIdentifier,
        WhitespacePolicy parameterIdentifierToTypeColon,
        WhitespacePolicy typeColonToIdentifier,
        WhitespacePolicy parameterIdentifiersSeparatorsOverall,
        WhitespacePolicy parameterIdentifiersAndTypeColonsOverall,
        WhitespacePolicy functionParametersToResultOrThrowsClause,
        WhitespacePolicy resultToResultType,
        WhitespacePolicy throwsToThrowsParenthesizeBlock,
        WhitespacePolicy throwsToResult,
        WhitespacePolicy resultToBody)
    {
        public WhitespacePolicy PreFuncKeywordSectionIndividual { get; } = preFuncKeywordSectionIndividual;

        public WhitespacePolicy PreFuncKeywordSectionOverall { get; } = preFuncKeywordSectionOverall;

        public WhitespacePolicy FunctionHeadFunctionNameOrOperator { get; } = functionHeadFunctionNameOrOperator;

        public WhitespacePolicy FunctionNameOrOperatorToGenericsOrParameters { get; } = functionNameOrOperatorToGenericsOrParameters;

        public WhitespacePolicy ParameterIdentifierToParameterSeparator { get; } = parameterIdentifierToParameterSeparator;

        public WhitespacePolicy ParameterSeparatorToParameterIdentifier { get; } = parameterSeparatorToParameterIdentifier;

        public WhitespacePolicy ParameterIdentifierToParameterIdentifier { get; } = parameterIdentifierToParameterIdentifier;

        public WhitespacePolicy ParameterIdentifierToTypeColon { get; } = parameterIdentifierToTypeColon;

        public WhitespacePolicy TypeColonToIdentifier { get; } = typeColonToIdentifier;

        public WhitespacePolicy ParameterIdentifiersSeparatorsOverall { get; } = parameterIdentifiersSeparatorsOverall;

        public WhitespacePolicy ParameterIdentifiersAndTypeColonsOverall { get; } = parameterIdentifiersAndTypeColonsOverall;

        public WhitespacePolicy FunctionParametersToResultOrThrowsClause { get; } = functionParametersToResultOrThrowsClause;

        public WhitespacePolicy ResultToResultType { get; } = resultToResultType;

        public WhitespacePolicy ThrowsToThrowsParenthesizeBlock { get; } = throwsToThrowsParenthesizeBlock;

        public WhitespacePolicy ThrowsToResult { get; } = throwsToResult;

        public WhitespacePolicy ResultToBody { get; } = resultToBody;
    }

    public enum IncorrectResultAndThrowClauses
    {
        AcceptAllMismatchedIfSingleOfEachOnly,
        AcceptAllMismatchedIfBodyAfterOrInProtocol,
        AcceptAllMismatchedIfBodyAfterElseFallBackToAllowSingleMismatched,
        AcceptAllMismatchedIfBodyAfterElseFallBackToNoMismatchedTakenIn,
        AcceptOnlyFirstOfEachIfMismatchedAndNoEarlyDuplicates,
        AcceptOnlyFirstOfEachIfMismatchedAndAllowDuplicates,
        AcceptAllMismatchedThrowsAndFallbackToMultipleResultTypeRuleForMismatchedResultTypes
    }

    public enum MultipleResultTypeBehavior
    {
        AllPartOfResult,
        SeparateStandaloneIfNoBody,
        SeparateStandaloneAlways,
        SeparateDeclarationIfCanBeMatchedThenStandaloneIfNoBody,
        SeparateDeclarationIfCanBeMatchedThenStandaloneAlways,
        SeparateDeclarationIfCanBeMatchedThenStatementIfCanBeMatchedThenStandaloneIfNoBody,
        SeparateDeclarationIfCanBeMatchedThenStatementIfCanBeMatchedThenStandaloneAlways,
        SeparateStatementIfCanBeMatchedThenStandaloneIfNoBody,
        SeparateStatementIfCanBeMatchedThenStandaloneAlways,
        SeparateStatementIfCanBeMatchedThenDeclarationIfCanBeMatchedThenStandaloneIfNoBody,
        SeparateStatementIfCanBeMatchedThenDeclarationIfCanBeMatchedThenStandaloneAlways,
    }

    public enum NoResultTypeArrowWithTypeBehavior
    {
        TypesAreAPartOfSignatureIfBodyPresent,
        TypeAreAPartOfSignatureIfWhitespacePolicyHolds,
        TypesAreAPartOfSignatureAlways,
        TypesAreNeverPartOfSignature,
    }
}
