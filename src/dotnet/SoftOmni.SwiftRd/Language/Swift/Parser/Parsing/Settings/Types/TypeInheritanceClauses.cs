using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public readonly struct TypeInheritanceClauses(
    bool allowEmptyTerm,
    MaximumElementLimit maximumConsecutiveTildeLimit,
    bool additionalTildeConsideredNextTerm,
    TypeInheritanceClauses.AttributesAfterTypeBehavior attributesAfterTypePolicy,
    MaximumElementLimit maximumAmountOfAttributesAfterTypeInSameTermPolicy,
    MaximumElementLimit maximumConsecutiveTypeIdentifiersInSameTermUnderSameTermBehaviorLimit,
    TypeInheritanceClauses.IdentifierAfterIdentifierBehavior identifierAfterIdentifierBeforeLimitPolicy,
    TypeInheritanceClauses.IdentifierAfterIdentifierNextTermOnlyBehavior
        identifierAfterIdentifierAfterLimitOnSameTermReached,
    TypeInheritanceClauses.LocalWhitespacePolicies whitespacePolicies,
    TypeIdentifiers firstTypeIdentifierInTerm,
    TypeIdentifiers followupSameTermTypeIdentifiersInTerm,
    TypeIdentifiers consecutiveFollowupNoSeparatorTypeIdentifiersInNextTerm)
{
    public bool AllowEmptyTerm { get; } = allowEmptyTerm;
    
    public TypeIdentifiers FirstTypeIdentifierInTerm { get; } = firstTypeIdentifierInTerm;

    public TypeIdentifiers FollowupSameTermTypeIdentifiersInTerm { get; } = followupSameTermTypeIdentifiersInTerm;

    public TypeIdentifiers ConsecutiveFollowupNoSeparatorTypeIdentifiersInNextTerm { get; } = consecutiveFollowupNoSeparatorTypeIdentifiersInNextTerm;

    public MaximumElementLimit MaximumConsecutiveTildeLimit { get; } = maximumConsecutiveTildeLimit;

    public bool AdditionalTildeConsideredNextTerm { get; } = additionalTildeConsideredNextTerm;

    public AttributesAfterTypeBehavior AttributesAfterTypePolicy { get; } = attributesAfterTypePolicy;

    public MaximumElementLimit MaximumAmountOfAttributesAfterTypeInSameTermPolicy { get; } = maximumAmountOfAttributesAfterTypeInSameTermPolicy;

    public MaximumElementLimit MaximumConsecutiveTypeIdentifiersInSameTermUnderSameTermBehaviorLimit { get; } = maximumConsecutiveTypeIdentifiersInSameTermUnderSameTermBehaviorLimit;

    public IdentifierAfterIdentifierBehavior IdentifierAfterIdentifierBeforeLimitPolicy { get; } = identifierAfterIdentifierBeforeLimitPolicy;

    public IdentifierAfterIdentifierNextTermOnlyBehavior IdentifierAfterIdentifierAfterLimitOnSameTermReached { get; } = identifierAfterIdentifierAfterLimitOnSameTermReached;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    // TODO: Consider Tilde options
    
    public readonly struct LocalWhitespacePolicies
    {
        public WhitespacePolicy AttributeToTildePolicy { get; }
    }
    
    public enum AttributesAfterTypeBehavior
    {
        PartOfTerm,
        PartOfNextTerm
    }
    
    public enum IdentifierAfterIdentifierBehavior
    {
        PartOfTerm,
        PartOfNextTermWithAttributes,
        PartOfNextTermWithoutAttributes,
    }
    
    public enum IdentifierAfterIdentifierNextTermOnlyBehavior
    {
        PartOfNextTermWithAttributes,
        PartOfNextTermWithoutAttributes,
    }
}
