using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct PropertyPolicies(
    bool allowMissingKeyword,
    bool allowMissingName,
    BracePolicy setterNameBracePolicy,
    MaximumElementLimit maximumMultipleCommaSeparatedInitializersLimit,
    MaximumElementLimit maximumBlockLimit,
    MaximumElementLimit maximumGetterSetterBlocksLimit,
    MaximumElementLimit maximumGetterSetterKeywordBlocksLimit,
    MaximumElementLimit maximumWillSetDidSetBlocksLimit,
    PropertyPolicies.WhitespacePolicies whitespacePolicy,
    MaximumElementLimit maximumGetterSubBlockLimit,
    MaximumElementLimit maximumSetterSubBlockLimit,
    MaximumElementLimit maximumGetterKeywordSubBlockLimit,
    MaximumElementLimit maximumSetterKeywordSubBlockLimit,
    MaximumElementLimit maximumWillSetSubBlockLimit,
    MaximumElementLimit maximumDidSetSubBlockLimit,
    MaximumElementLimit maximumGetterSetterKeywordSubBlocksInGetterSetterBlocksLimit,
    MaximumElementLimit maximumGetterKeywordSubBlocksInGetterSetterBlocksLimit,
    MaximumElementLimit maximumSetterKeywordSubBlocksInGetterSetterBlocksLimit,
    MaximumElementLimit maximumWillSetDidSetSubBlocksInGetterSetterBlocksLimit,
    MaximumElementLimit maximumWillSetSubBlocksInGetterSetterBlocksLimit,
    MaximumElementLimit maximumDidSetSubBlocksInGetterSetterBlocksLimit,
    MaximumElementLimit maximumGetterSetterSubBlocksInGetterSetterKeywordBlocksLimit,
    MaximumElementLimit maximumGetterSubBlocksInGetterSetterKeywordBlocksLimit,
    MaximumElementLimit maximumSetterSubBlocksInGetterSetterKeywordBlocksLimit,
    MaximumElementLimit maximumWillSetDidSetSubBlocksInGetterSetterKeywordBlocksLimit,
    MaximumElementLimit maximumWillSetSubBlocksInGetterSetterKeywordBlocksLimit,
    MaximumElementLimit maximumDidSetSubBlocksInGetterSetterKeywordBlocksLimit,
    MaximumElementLimit maximumGetterSetterSubBlocksInWillSetDidSetBlocksLimit,
    MaximumElementLimit maximumGetterSubBlocksInWillSetDidSetBlocksLimit,
    MaximumElementLimit maximumSetterSubBlocksInWillSetDidSetBlocksLimit,
    MaximumElementLimit maximumGetterSetterKeywordSubBlocksInWillSetDidSetBlocksLimit,
    MaximumElementLimit maximumGetterKeywordSubBlocksInWillSetDidSetBlocksLimit,
    MaximumElementLimit maximumSetterKeywordSubBlocksInWillSetDidSetBlocksLimit)
{
    public bool AllowMissingKeyword { get; } = allowMissingKeyword;

    public bool AllowMissingName { get; } = allowMissingName;

    public BracePolicy SetterNameBracePolicy { get; } = setterNameBracePolicy;

    public MaximumElementLimit MaximumMultipleCommaSeparatedInitializersLimit { get; } = maximumMultipleCommaSeparatedInitializersLimit;

    public MaximumElementLimit MaximumBlockLimit { get; } = maximumBlockLimit;

    public MaximumElementLimit MaximumGetterSetterBlocksLimit { get; } = maximumGetterSetterBlocksLimit;

    public MaximumElementLimit MaximumGetterSetterKeywordBlocksLimit { get; } = maximumGetterSetterKeywordBlocksLimit;

    public MaximumElementLimit MaximumWillSetDidSetBlocksLimit { get; } = maximumWillSetDidSetBlocksLimit;

    public WhitespacePolicies WhitespacePolicy { get; } = whitespacePolicy;

    public bool AllowsBlocks => MaximumBlockLimit.IsAllowed();

    public bool AllowsGetterSetterBlocks => MaximumGetterSetterBlocksLimit.IsAllowed();

    public bool AllowsGetterSetterKeywordBlocks => MaximumGetterSetterKeywordBlocksLimit.IsAllowed();

    public bool AllowsWillSetDidSetBlocks => MaximumWillSetDidSetBlocksLimit.IsAllowed();

    public bool AllowsInfiniteBlocks => MaximumBlockLimit.IsInfiniteQuantityAllowed();

    public bool AllowsInfiniteGetterSetterBlocks => MaximumGetterSetterBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsInfiniteGetterSetterKeywordBlocks => MaximumGetterSetterKeywordBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsInfiniteWillSetDidSetBlocks => MaximumWillSetDidSetBlocksLimit.IsInfiniteQuantityAllowed();

    public MaximumElementLimit MaximumGetterSubBlockLimit { get; } = maximumGetterSubBlockLimit;

    public MaximumElementLimit MaximumSetterSubBlockLimit { get; } = maximumSetterSubBlockLimit;

    public MaximumElementLimit MaximumGetterKeywordSubBlockLimit { get; } = maximumGetterKeywordSubBlockLimit;

    public MaximumElementLimit MaximumSetterKeywordSubBlockLimit { get; } = maximumSetterKeywordSubBlockLimit;

    public MaximumElementLimit MaximumWillSetSubBlockLimit { get; } = maximumWillSetSubBlockLimit;

    public MaximumElementLimit MaximumDidSetSubBlockLimit { get; } = maximumDidSetSubBlockLimit;

    public MaximumElementLimit MaximumGetterSetterKeywordSubBlocksInGetterSetterBlocksLimit { get; } =
        maximumGetterSetterKeywordSubBlocksInGetterSetterBlocksLimit;

    public MaximumElementLimit MaximumGetterKeywordSubBlocksInGetterSetterBlocksLimit { get; } =
        maximumGetterKeywordSubBlocksInGetterSetterBlocksLimit;

    public MaximumElementLimit MaximumSetterKeywordSubBlocksInGetterSetterBlocksLimit { get; } =
        maximumSetterKeywordSubBlocksInGetterSetterBlocksLimit;

    public MaximumElementLimit MaximumWillSetDidSetSubBlocksInGetterSetterBlocksLimit { get; } =
        maximumWillSetDidSetSubBlocksInGetterSetterBlocksLimit;

    public MaximumElementLimit MaximumWillSetSubBlocksInGetterSetterBlocksLimit { get; } = maximumWillSetSubBlocksInGetterSetterBlocksLimit;

    public MaximumElementLimit MaximumDidSetSubBlocksInGetterSetterBlocksLimit { get; } = maximumDidSetSubBlocksInGetterSetterBlocksLimit;

    public MaximumElementLimit MaximumGetterSetterSubBlocksInGetterSetterKeywordBlocksLimit { get; } =
        maximumGetterSetterSubBlocksInGetterSetterKeywordBlocksLimit;

    public MaximumElementLimit MaximumGetterSubBlocksInGetterSetterKeywordBlocksLimit { get; } =
        maximumGetterSubBlocksInGetterSetterKeywordBlocksLimit;

    public MaximumElementLimit MaximumSetterSubBlocksInGetterSetterKeywordBlocksLimit { get; } =
        maximumSetterSubBlocksInGetterSetterKeywordBlocksLimit;

    public MaximumElementLimit MaximumWillSetDidSetSubBlocksInGetterSetterKeywordBlocksLimit { get; } =
        maximumWillSetDidSetSubBlocksInGetterSetterKeywordBlocksLimit;

    public MaximumElementLimit MaximumWillSetSubBlocksInGetterSetterKeywordBlocksLimit { get; } =
        maximumWillSetSubBlocksInGetterSetterKeywordBlocksLimit;

    public MaximumElementLimit MaximumDidSetSubBlocksInGetterSetterKeywordBlocksLimit { get; } =
        maximumDidSetSubBlocksInGetterSetterKeywordBlocksLimit;

    public MaximumElementLimit MaximumGetterSetterSubBlocksInWillSetDidSetBlocksLimit { get; } =
        maximumGetterSetterSubBlocksInWillSetDidSetBlocksLimit;

    public MaximumElementLimit MaximumGetterSubBlocksInWillSetDidSetBlocksLimit { get; } = 
        maximumGetterSubBlocksInWillSetDidSetBlocksLimit;

    public MaximumElementLimit MaximumSetterSubBlocksInWillSetDidSetBlocksLimit { get; } = 
        maximumSetterSubBlocksInWillSetDidSetBlocksLimit;

    public MaximumElementLimit MaximumGetterSetterKeywordSubBlocksInWillSetDidSetBlocksLimit { get; } =
        maximumGetterSetterKeywordSubBlocksInWillSetDidSetBlocksLimit;

    public MaximumElementLimit MaximumGetterKeywordSubBlocksInWillSetDidSetBlocksLimit { get; } =
        maximumGetterKeywordSubBlocksInWillSetDidSetBlocksLimit;

    public MaximumElementLimit MaximumSetterKeywordSubBlocksInWillSetDidSetBlocksLimit { get; } =
        maximumSetterKeywordSubBlocksInWillSetDidSetBlocksLimit;

    public bool AllowsGetterSubBlock => MaximumGetterSubBlockLimit.IsAllowed();

    public bool AllowsInfiniteGetterSubBlock => MaximumGetterSubBlockLimit.IsInfiniteQuantityAllowed();

    public bool AllowsSetterSubBlock => MaximumSetterSubBlockLimit.IsAllowed();

    public bool AllowsInfiniteSetterSubBlock => MaximumSetterSubBlockLimit.IsInfiniteQuantityAllowed();

    public bool AllowsGetterKeywordSubBlock => MaximumGetterKeywordSubBlockLimit.IsAllowed();

    public bool AllowsInfiniteGetterKeywordSubBlock => MaximumGetterKeywordSubBlockLimit.IsInfiniteQuantityAllowed();

    public bool AllowsSetterKeywordSubBlock => MaximumSetterKeywordSubBlockLimit.IsAllowed();

    public bool AllowsInfiniteSetterKeywordSubBlock => MaximumSetterKeywordSubBlockLimit.IsInfiniteQuantityAllowed();

    public bool AllowsWillSetSubBlock => MaximumWillSetSubBlockLimit.IsAllowed();

    public bool AllowsInfiniteWillSetSubBlock => MaximumWillSetSubBlockLimit.IsInfiniteQuantityAllowed();

    public bool AllowsDidSetSubBlock => MaximumDidSetSubBlockLimit.IsAllowed();

    public bool AllowsInfiniteDidSetSubBlock => MaximumDidSetSubBlockLimit.IsInfiniteQuantityAllowed();

    public bool AllowsGetterSetterKeywordSubBlocksInGetterSetterBlocks => MaximumGetterSetterKeywordSubBlocksInGetterSetterBlocksLimit.IsAllowed();

    public bool AllowsInfiniteGetterSetterKeywordSubBlocksInGetterSetterBlocks =>
        MaximumGetterSetterKeywordSubBlocksInGetterSetterBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsGetterKeywordSubBlocksInGetterSetterBlocks => MaximumGetterKeywordSubBlocksInGetterSetterBlocksLimit.IsAllowed();

    public bool AllowsInfiniteGetterKeywordSubBlocksInGetterSetterBlocks =>
        MaximumGetterKeywordSubBlocksInGetterSetterBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsSetterKeywordSubBlocksInGetterSetterBlocks => MaximumSetterKeywordSubBlocksInGetterSetterBlocksLimit.IsAllowed();

    public bool AllowsInfiniteSetterKeywordSubBlocksInGetterSetterBlocks =>
        MaximumSetterKeywordSubBlocksInGetterSetterBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsWillSetDidSetSubBlocksInGetterSetterBlocks => MaximumWillSetDidSetSubBlocksInGetterSetterBlocksLimit.IsAllowed();

    public bool AllowsInfiniteWillSetDidSetSubBlocksInGetterSetterBlocks =>
        MaximumWillSetDidSetSubBlocksInGetterSetterBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsWillSetSubBlocksInGetterSetterBlocks => MaximumWillSetSubBlocksInGetterSetterBlocksLimit.IsAllowed();

    public bool AllowsInfiniteWillSetSubBlocksInGetterSetterBlocks => MaximumWillSetSubBlocksInGetterSetterBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsDidSetSubBlocksInGetterSetterBlocks => MaximumDidSetSubBlocksInGetterSetterBlocksLimit.IsAllowed();

    public bool AllowsInfiniteDidSetSubBlocksInGetterSetterBlocks => MaximumDidSetSubBlocksInGetterSetterBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsGetterSetterSubBlocksInGetterSetterKeywordBlocks => MaximumGetterSetterSubBlocksInGetterSetterKeywordBlocksLimit.IsAllowed();

    public bool AllowsInfiniteGetterSetterSubBlocksInGetterSetterKeywordBlocks =>
        MaximumGetterSetterSubBlocksInGetterSetterKeywordBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsGetterSubBlocksInGetterSetterKeywordBlocks => MaximumGetterSubBlocksInGetterSetterKeywordBlocksLimit.IsAllowed();

    public bool AllowsInfiniteGetterSubBlocksInGetterSetterKeywordBlocks =>
        MaximumGetterSubBlocksInGetterSetterKeywordBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsSetterSubBlocksInGetterSetterKeywordBlocks => MaximumSetterSubBlocksInGetterSetterKeywordBlocksLimit.IsAllowed();

    public bool AllowsInfiniteSetterSubBlocksInGetterSetterKeywordBlocks =>
        MaximumSetterSubBlocksInGetterSetterKeywordBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsWillSetDidSetSubBlocksInGetterSetterKeywordBlocks => MaximumWillSetDidSetSubBlocksInGetterSetterKeywordBlocksLimit.IsAllowed();

    public bool AllowsInfiniteWillSetDidSetSubBlocksInGetterSetterKeywordBlocks =>
        MaximumWillSetDidSetSubBlocksInGetterSetterKeywordBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsWillSetSubBlocksInGetterSetterKeywordBlocks => MaximumWillSetSubBlocksInGetterSetterKeywordBlocksLimit.IsAllowed();

    public bool AllowsInfiniteWillSetSubBlocksInGetterSetterKeywordBlocks =>
        MaximumWillSetSubBlocksInGetterSetterKeywordBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsDidSetSubBlocksInGetterSetterKeywordBlocks => MaximumDidSetSubBlocksInGetterSetterKeywordBlocksLimit.IsAllowed();

    public bool AllowsInfiniteDidSetSubBlocksInGetterSetterKeywordBlocks =>
        MaximumDidSetSubBlocksInGetterSetterKeywordBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsGetterSetterSubBlocksInWillSetDidSetBlocks => MaximumGetterSetterSubBlocksInWillSetDidSetBlocksLimit.IsAllowed();

    public bool AllowsInfiniteGetterSetterSubBlocksInWillSetDidSetBlocks =>
        MaximumGetterSetterSubBlocksInWillSetDidSetBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsGetterSubBlocksInWillSetDidSetBlocks => MaximumGetterSubBlocksInWillSetDidSetBlocksLimit.IsAllowed();

    public bool AllowsInfiniteGetterSubBlocksInWillSetDidSetBlocks => MaximumGetterSubBlocksInWillSetDidSetBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsSetterSubBlocksInWillSetDidSetBlocks => MaximumSetterSubBlocksInWillSetDidSetBlocksLimit.IsAllowed();

    public bool AllowsInfiniteSetterSubBlocksInWillSetDidSetBlocks => MaximumSetterSubBlocksInWillSetDidSetBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsGetterSetterKeywordSubBlocksInWillSetDidSetBlocks => MaximumGetterSetterKeywordSubBlocksInWillSetDidSetBlocksLimit.IsAllowed();

    public bool AllowsInfiniteGetterSetterKeywordSubBlocksInWillSetDidSetBlocks =>
        MaximumGetterSetterKeywordSubBlocksInWillSetDidSetBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsGetterKeywordSubBlocksInWillSetDidSetBlocks => MaximumGetterKeywordSubBlocksInWillSetDidSetBlocksLimit.IsAllowed();

    public bool AllowsInfiniteGetterKeywordSubBlocksInWillSetDidSetBlocks =>
        MaximumGetterKeywordSubBlocksInWillSetDidSetBlocksLimit.IsInfiniteQuantityAllowed();

    public bool AllowsSetterKeywordSubBlocksInWillSetDidSetBlocks => MaximumSetterKeywordSubBlocksInWillSetDidSetBlocksLimit.IsAllowed();

    public bool AllowsInfiniteSetterKeywordSubBlocksInWillSetDidSetBlocks =>
        MaximumSetterKeywordSubBlocksInWillSetDidSetBlocksLimit.IsInfiniteQuantityAllowed();

    public readonly struct WhitespacePolicies(
        WhitespacePolicy attributesDeclarationModifierWhitespacePolicy,
        WhitespacePolicy declarationModifierKeywordWhitespacePolicy,
        WhitespacePolicy attributesKeywordWhitespacePolicy,
        WhitespacePolicy overallPreKeywordWhitespacePolicy,
        WhitespacePolicy preAndPostKeywordJoiningWhitespacePolicy,
        WhitespacePolicy keywordNameOrPatternWhitespacePolicy,
        WhitespacePolicy patternSeparationBeforeCommaWhitespacePolicy,
        WhitespacePolicy patternSeparationAfterCommaWhitespacePolicy,
        WhitespacePolicy patternToPatternSeparationOverallWhitespacePolicy,
        WhitespacePolicy nameToTypeAnnotationOrInitializerWhitespacePolicy,
        WhitespacePolicy typeAnnotationOrInitializerToBlockWhitespacePolicy,
        WhitespacePolicy nameToBlockWhitespacePolicy,
        WhitespacePolicy nameToBlockOverallWhitespacePolicy,
        WhitespacePolicy keywordOrSeparatingCommaTypeAnnotationOrInitializerWhitespacePolicy,
        WhitespacePolicy keywordOrSeparatingCommaTypeAnnotationOrInitializerOverallWhitespacePolicy,
        WhitespacePolicy keywordOrSeparatingCommaBlockWhitespacePolicy,
        WhitespacePolicy keywordOrSeparatingCommaBlockOverallBlockPolicy,
        WhitespacePolicy attributeToMutationModifierBlockKeywordWhitespacePolicy,
        WhitespacePolicy mutationModifierToBlockKeywordWhitespacePolicy,
        WhitespacePolicy attributeToBlockKeywordWhitespacePolicy,
        WhitespacePolicy attributeToBlockKeywordOverallWhitespacePolicy,
        WhitespacePolicy preKeywordPostKeywordWhitespacePolicy,
        WhitespacePolicy preKeywordPostKeywordWhitespaceOverallPolicy,
        WhitespacePolicy setterNamePreWhitespacePolicy,
        WhitespacePolicy setterNamePostWhitespacePolicy)
    {
        public WhitespacePolicy AttributesDeclarationModifierWhitespacePolicy { get; } = attributesDeclarationModifierWhitespacePolicy;

        public WhitespacePolicy DeclarationModifierKeywordWhitespacePolicy { get; } = declarationModifierKeywordWhitespacePolicy;

        public WhitespacePolicy AttributesKeywordWhitespacePolicy { get; } = attributesKeywordWhitespacePolicy;

        public WhitespacePolicy OverallPreKeywordWhitespacePolicy { get; } = overallPreKeywordWhitespacePolicy;

        public WhitespacePolicy PreAndPostKeywordJoiningWhitespacePolicy { get; } = preAndPostKeywordJoiningWhitespacePolicy;

        public WhitespacePolicy KeywordNameOrPatternWhitespacePolicy { get; } = keywordNameOrPatternWhitespacePolicy;

        public WhitespacePolicy PatternSeparationBeforeCommaWhitespacePolicy { get; } = patternSeparationBeforeCommaWhitespacePolicy;

        public WhitespacePolicy PatternSeparationAfterCommaWhitespacePolicy { get; } = patternSeparationAfterCommaWhitespacePolicy;

        public WhitespacePolicy PatternToPatternSeparationOverallWhitespacePolicy { get; } = patternToPatternSeparationOverallWhitespacePolicy;

        public WhitespacePolicy NameToTypeAnnotationOrInitializerWhitespacePolicy { get; } = nameToTypeAnnotationOrInitializerWhitespacePolicy;

        public WhitespacePolicy TypeAnnotationOrInitializerToBlockWhitespacePolicy { get; } = typeAnnotationOrInitializerToBlockWhitespacePolicy;

        public WhitespacePolicy NameToBlockWhitespacePolicy { get; } = nameToBlockWhitespacePolicy;

        public WhitespacePolicy NameToBlockOverallWhitespacePolicy { get; } = nameToBlockOverallWhitespacePolicy;

        public WhitespacePolicy KeywordOrSeparatingCommaTypeAnnotationOrInitializerWhitespacePolicy { get; } =
            keywordOrSeparatingCommaTypeAnnotationOrInitializerWhitespacePolicy;

        public WhitespacePolicy KeywordOrSeparatingCommaTypeAnnotationOrInitializerOverallWhitespacePolicy { get; } =
            keywordOrSeparatingCommaTypeAnnotationOrInitializerOverallWhitespacePolicy;

        public WhitespacePolicy KeywordOrSeparatingCommaBlockWhitespacePolicy { get; } = keywordOrSeparatingCommaBlockWhitespacePolicy;

        public WhitespacePolicy KeywordOrSeparatingCommaBlockOverallBlockPolicy { get; } = keywordOrSeparatingCommaBlockOverallBlockPolicy;

        public WhitespacePolicy AttributeToMutationModifierBlockKeywordWhitespacePolicy { get; } =
            attributeToMutationModifierBlockKeywordWhitespacePolicy;

        public WhitespacePolicy MutationModifierToBlockKeywordWhitespacePolicy { get; } = mutationModifierToBlockKeywordWhitespacePolicy;

        public WhitespacePolicy AttributeToBlockKeywordWhitespacePolicy { get; } = attributeToBlockKeywordWhitespacePolicy;

        public WhitespacePolicy AttributeToBlockKeywordOverallWhitespacePolicy { get; } = attributeToBlockKeywordOverallWhitespacePolicy;

        public WhitespacePolicy PreKeywordPostKeywordWhitespacePolicy { get; } = preKeywordPostKeywordWhitespacePolicy;

        public WhitespacePolicy PreKeywordPostKeywordWhitespaceOverallPolicy { get; } = preKeywordPostKeywordWhitespaceOverallPolicy;

        public WhitespacePolicy SetterNamePreWhitespacePolicy { get; } = setterNamePreWhitespacePolicy;

        public WhitespacePolicy SetterNamePostWhitespacePolicy { get; } = setterNamePostWhitespacePolicy;
    }
}