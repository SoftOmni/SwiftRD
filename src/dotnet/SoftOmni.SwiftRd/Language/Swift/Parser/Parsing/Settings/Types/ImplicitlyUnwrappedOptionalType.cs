using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public readonly struct ImplicitlyUnwrappedOptionalType(bool allowMissingType, ImplicitlyUnwrappedOptionalType.LocalWhitespacePolicies whitespacePolicies)
{
    public bool AllowMissingType { get; } = allowMissingType;
    
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy typeToExclamationMarkPolicy)
    {
        public WhitespacePolicy TypeToExclamationMarkPolicy { get; } = typeToExclamationMarkPolicy;
    }
}
