using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public readonly struct FunctionTypes(
    Functions functions,
    bool allowDeclarationModifiers,
    bool allowParameterNames,
    bool allowBody)
{
    public Functions Functions { get; } = functions;

    public bool AllowDeclarationModifiers { get; } = allowDeclarationModifiers;

    public bool AllowParameterNames { get; } = allowParameterNames;

    public bool AllowBody { get; } = allowBody;

    public Functions.WhitespacePolicies WhitespacePolicies => Functions.WhitespacePolicy;
}
