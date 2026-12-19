using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public readonly struct ProtocolCompositionTypes(
    MaximumElementLimit maximumConsecutiveAmpersandsLimit,
    MaximumElementLimit maximumEmptyAndMissingTypeIdentifiers,
    ProtocolCompositionTypes.LocalWhitespacePolicies whitespacePolicies)
{
    public MaximumElementLimit MaximumConsecutiveAmpersandsLimit { get; } = maximumConsecutiveAmpersandsLimit;

    public MaximumElementLimit MaximumEmptyAndMissingTypeIdentifiers { get; } = maximumEmptyAndMissingTypeIdentifiers;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy typeIdentifierToAmpersandPolicy,
        WhitespacePolicy ampersandToTypeIdentifierPolicy,
        WhitespacePolicy ampersandToAmpersandDirectPolicy,
        WhitespacePolicy ampersandToAmpersandOverallPolicy)
    {
        public WhitespacePolicy TypeIdentifierToAmpersandPolicy { get; } = typeIdentifierToAmpersandPolicy;

        public WhitespacePolicy AmpersandToTypeIdentifierPolicy { get; } = ampersandToTypeIdentifierPolicy;

        public WhitespacePolicy AmpersandToAmpersandDirectPolicy { get; } = ampersandToAmpersandDirectPolicy;

        public WhitespacePolicy AmpersandToAmpersandOverallPolicy { get; } = ampersandToAmpersandOverallPolicy;
    }
}
