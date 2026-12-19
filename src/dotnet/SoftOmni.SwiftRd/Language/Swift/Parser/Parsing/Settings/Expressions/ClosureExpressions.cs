using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct ClosureExpressions(
    BracePolicy closureExpressionBraces,
    MaximumElementLimit maximumNumberOfAttributesAfterClosureSignatureAllowed,
    bool allowMissingClosureParameterClause,
    bool allowMissingInKeyword,
    bool allowOutOfOrderBeforeInKeywordOrStatements,
    MaximumElementLimit maximumCaptureListsInOrderConsecutiveLimit,
    MaximumElementLimit maximumOutOfOrderCaptureListsLimit,
    MaximumElementLimit maximumPreExpectedOutOfOrderClosureParameterClausesLimit,
    MaximumElementLimit maximumExpectedClosureParameterClausesLimit,
    MaximumElementLimit maximumPostExpectedOutOfOrderParameterClausesLimit,
    MaximumElementLimit maximumPreExpectedOutOfOrderClosureAsyncKeywordLimit,
    MaximumElementLimit maximumExpectedClosureAsyncKeywordLimit,
    MaximumElementLimit maximumPostExpectedOutOfOrderAsyncKeywordLimit,
    MaximumElementLimit maximumPreExpectedOutOfOrderClosureThrowClausesLimit,
    MaximumElementLimit maximumExpectedClosureThrowClausesLimit,
    MaximumElementLimit maximumPostExpectedOutOfOrderThrowClausesLimit,
    MaximumElementLimit maximumPreExpectedOutOfOrderClosureFunctionResultsLimit,
    MaximumElementLimit maximumExpectedClosureFunctionResultsLimit,
    MaximumElementLimit maximumPostExpectedOutOfOrderFunctionResultsLimit,
    BracePolicy closureParameterClauseBraces,
    bool allowLeadingCommaInParameterClause,
    BracePolicy captureListClauseBraces,
    bool allowLeadingCommaInCaptureList,
    bool allowMissingClosureParameterNameWithNonVariadic,
    bool allowMissingClosureParameterNameWithVariadic,
    bool allowMissingTypeAnnotationInVariadicClosureParameter,
    ClosureExpressions.OutOfOrderClosureParameterNameOrNamesBehavior ofOrderClosureParameterNameOrNamesBehaviorPolicy,
    ClosureExpressions.EqualsAndSelfExpressionInCaptureListItemBehavior
        equalsAndSelfExpressionInCaptureListItemBehaviorPolicy,
    MaximumElementLimit allCaptureSpecifiersAfterExpectedBeforeMainPartLimit,
    MaximumElementLimit weakCaptureSpecifiersAfterExpectedBeforeMainPart,
    MaximumElementLimit allUnownedCaptureSpecifiersAfterExpectedBeforeMainPart,
    MaximumElementLimit safeCaptureSpecifiersAfterExpectedBeforeMainPart,
    MaximumElementLimit unSafeCaptureSpecifiersAfterExpectedBeforeMainPart,
    MaximumElementLimit allCaptureSpecifiersAfterExpectedLimit,
    MaximumElementLimit weakCaptureSpecifiersAfterExpectedLimit,
    MaximumElementLimit allUnownedCaptureSpecifiersAfterExpectedLimit,
    MaximumElementLimit safeCaptureSpecifiersAfterExpectedLimit,
    MaximumElementLimit unSafeCaptureSpecifiersAfterExpectedLimit,
    ClosureExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public BracePolicy ClosureExpressionBraces { get; } = closureExpressionBraces;

    public MaximumElementLimit MaximumNumberOfAttributesAfterClosureSignatureAllowed { get; } =
        maximumNumberOfAttributesAfterClosureSignatureAllowed;

    public bool AllowMissingClosureParameterClause { get; } = allowMissingClosureParameterClause;

    public bool AllowMissingInKeyword { get; } = allowMissingInKeyword;

    public bool AllowOutOfOrderBeforeInKeywordOrStatements { get; } = allowOutOfOrderBeforeInKeywordOrStatements;

    public MaximumElementLimit MaximumCaptureListsInOrderConsecutiveLimit { get; } =
        maximumCaptureListsInOrderConsecutiveLimit;

    public MaximumElementLimit MaximumOutOfOrderCaptureListsLimit { get; } = maximumOutOfOrderCaptureListsLimit;

    public MaximumElementLimit MaximumPreExpectedOutOfOrderClosureParameterClausesLimit { get; } =
        maximumPreExpectedOutOfOrderClosureParameterClausesLimit;

    public MaximumElementLimit MaximumExpectedClosureParameterClausesLimit { get; } =
        maximumExpectedClosureParameterClausesLimit;

    public MaximumElementLimit MaximumPostExpectedOutOfOrderParameterClausesLimit { get; } =
        maximumPostExpectedOutOfOrderParameterClausesLimit;

    public MaximumElementLimit MaximumPreExpectedOutOfOrderClosureAsyncKeywordLimit { get; } =
        maximumPreExpectedOutOfOrderClosureAsyncKeywordLimit;

    public MaximumElementLimit MaximumExpectedClosureAsyncKeywordLimit { get; } =
        maximumExpectedClosureAsyncKeywordLimit;

    public MaximumElementLimit MaximumPostExpectedOutOfOrderAsyncKeywordLimit { get; } =
        maximumPostExpectedOutOfOrderAsyncKeywordLimit;

    public MaximumElementLimit MaximumPreExpectedOutOfOrderClosureThrowClausesLimit { get; } =
        maximumPreExpectedOutOfOrderClosureThrowClausesLimit;

    public MaximumElementLimit MaximumExpectedClosureThrowClausesLimit { get; } =
        maximumExpectedClosureThrowClausesLimit;

    public MaximumElementLimit MaximumPostExpectedOutOfOrderThrowClausesLimit { get; } =
        maximumPostExpectedOutOfOrderThrowClausesLimit;

    public MaximumElementLimit MaximumPreExpectedOutOfOrderClosureFunctionResultsLimit { get; } =
        maximumPreExpectedOutOfOrderClosureFunctionResultsLimit;

    public MaximumElementLimit MaximumExpectedClosureFunctionResultsLimit { get; } =
        maximumExpectedClosureFunctionResultsLimit;

    public MaximumElementLimit MaximumPostExpectedOutOfOrderFunctionResultsLimit { get; } =
        maximumPostExpectedOutOfOrderFunctionResultsLimit;

    public BracePolicy ClosureParameterClauseBraces { get; } = closureParameterClauseBraces;

    public bool AllowLeadingCommaInParameterClause { get; } = allowLeadingCommaInParameterClause;

    public BracePolicy CaptureListClauseBraces { get; } = captureListClauseBraces;

    public bool AllowLeadingCommaInCaptureList { get; } = allowLeadingCommaInCaptureList;

    public bool AllowMissingClosureParameterNameWithNonVariadic { get; } =
        allowMissingClosureParameterNameWithNonVariadic;

    public bool AllowMissingClosureParameterNameWithVariadic { get; } = allowMissingClosureParameterNameWithVariadic;

    public bool AllowMissingTypeAnnotationInVariadicClosureParameter { get; } =
        allowMissingTypeAnnotationInVariadicClosureParameter;

    public OutOfOrderClosureParameterNameOrNamesBehavior OfOrderClosureParameterNameOrNamesBehaviorPolicy { get; } =
        ofOrderClosureParameterNameOrNamesBehaviorPolicy;

    public EqualsAndSelfExpressionInCaptureListItemBehavior EqualsAndSelfExpressionInCaptureListItemBehaviorPolicy
    {
        get;
    } = equalsAndSelfExpressionInCaptureListItemBehaviorPolicy;

    public MaximumElementLimit AllCaptureSpecifiersAfterExpectedBeforeMainPartLimit { get; } =
        allCaptureSpecifiersAfterExpectedBeforeMainPartLimit;

    public MaximumElementLimit WeakCaptureSpecifiersAfterExpectedBeforeMainPart { get; } =
        weakCaptureSpecifiersAfterExpectedBeforeMainPart;

    public MaximumElementLimit AllUnownedCaptureSpecifiersAfterExpectedBeforeMainPart { get; } =
        allUnownedCaptureSpecifiersAfterExpectedBeforeMainPart;

    public MaximumElementLimit SafeCaptureSpecifiersAfterExpectedBeforeMainPart { get; } =
        safeCaptureSpecifiersAfterExpectedBeforeMainPart;

    public MaximumElementLimit UnSafeCaptureSpecifiersAfterExpectedBeforeMainPart { get; } =
        unSafeCaptureSpecifiersAfterExpectedBeforeMainPart;

    public MaximumElementLimit AllCaptureSpecifiersAfterExpectedLimit { get; } = allCaptureSpecifiersAfterExpectedLimit;

    public MaximumElementLimit WeakCaptureSpecifiersAfterExpectedLimit { get; } =
        weakCaptureSpecifiersAfterExpectedLimit;

    public MaximumElementLimit AllUnownedCaptureSpecifiersAfterExpectedLimit { get; } =
        allUnownedCaptureSpecifiersAfterExpectedLimit;

    public MaximumElementLimit SafeCaptureSpecifiersAfterExpectedLimit { get; } =
        safeCaptureSpecifiersAfterExpectedLimit;

    public MaximumElementLimit UnSafeCaptureSpecifiersAfterExpectedLimit { get; } =
        unSafeCaptureSpecifiersAfterExpectedLimit;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public enum OutOfOrderClosureParameterNameOrNamesBehavior
    {
        SeparateOutAsSeparateParameters,
        AllIncludedInSameParameter,
        OnlyFirstIncludedInSameParameter
    }

    public enum EqualsAndSelfExpressionInCaptureListItemBehavior
    {
        ConsiderAsSelfExpressionAndSeparateCaptureListItemAlways,
        ConsiderAsSelfExpressionIfMoreThanOneTerm
    }

    public readonly struct LocalWhitespacePolicies
    {
        // TODO
    }
}