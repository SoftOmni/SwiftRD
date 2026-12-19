using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public readonly struct TypeAnnotations(
    bool allowMissingType,
    bool interpretMoreThanDoubleColonAsModuleSelectorAlwaysWhenExternalGrammarAllowsIt,
    MaximumElementLimit maximumConsecutiveColonsLimit,
    TypeAnnotations.LocalWhitespacePolicies whitespacePolicies)
{
    public bool AllowMissingType { get; } = allowMissingType;

    public bool InterpretMoreThanDoubleColonAsModuleSelectorAlwaysWhenExternalGrammarAllowsIt { get; } = interpretMoreThanDoubleColonAsModuleSelectorAlwaysWhenExternalGrammarAllowsIt;

    public MaximumElementLimit MaximumConsecutiveColonsLimit { get; } = maximumConsecutiveColonsLimit;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy colonToTypeDirectPolicy,
        WhitespacePolicy colonToTypeOverallPolicy,
        WhitespacePolicy colonToColonDirectPolicy,
        WhitespacePolicy colonToAttributesPolicy,
        WhitespacePolicy attributesToTypePolicy)
    {
        public WhitespacePolicy ColonToTypeDirectPolicy { get; } = colonToTypeDirectPolicy;

        public WhitespacePolicy ColonToTypeOverallPolicy { get; } = colonToTypeOverallPolicy;

        public WhitespacePolicy ColonToColonDirectPolicy { get; } = colonToColonDirectPolicy;

        public WhitespacePolicy ColonToAttributesPolicy { get; } = colonToAttributesPolicy;

        public WhitespacePolicy AttributesToTypePolicy { get; } = attributesToTypePolicy;
    }
}
