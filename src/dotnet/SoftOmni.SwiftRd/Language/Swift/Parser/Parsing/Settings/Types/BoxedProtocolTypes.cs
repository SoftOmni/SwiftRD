using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public struct BoxedProtocolTypes(bool allowMissingType, BoxedProtocolTypes.LocalWhitespacePolicies whitespacePolicies)
{
    public bool AllowMissingType { get; } = allowMissingType;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy anyKeywordToTypePolicy)
    {
        public WhitespacePolicy AnyKeywordToTypePolicy { get; } = anyKeywordToTypePolicy;
    }
}
