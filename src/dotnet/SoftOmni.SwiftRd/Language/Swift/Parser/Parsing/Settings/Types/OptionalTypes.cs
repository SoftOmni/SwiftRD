using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public readonly struct OptionalTypes(bool allowMissingType, OptionalTypes.LocalWhitespacePolicies whitespacePolicies)
{
    public bool AllowMissingType { get; } = allowMissingType;
    
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy typeToQuestionMarkPolicy)
    {
        public WhitespacePolicy TypeToQuestionMarkPolicy { get; } = typeToQuestionMarkPolicy;
    }
}
