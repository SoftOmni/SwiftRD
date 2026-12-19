using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct DeclarationModifiers(BracePolicy bracePolicy)
{
    public BracePolicy BracePolicy { get; } = bracePolicy;
}
