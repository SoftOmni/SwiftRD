namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct Structures(DeclarationWithMembers generalSettings, bool acceptFinals)
{
    public DeclarationWithMembers GeneralSettings { get; } = generalSettings;
    
    public bool AcceptFinals { get; } = acceptFinals;
}
