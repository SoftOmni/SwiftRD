namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct Protocols(DeclarationWithMembers generalSettings, bool acceptFinals, bool acceptIllegalBodyDeclarationsWithBodies)
{
    public DeclarationWithMembers GeneralSettings { get; } = generalSettings;
    
    public bool AcceptIllegalBodyDeclarationsWithBodies { get; } = acceptIllegalBodyDeclarationsWithBodies;

    public bool AcceptFinals { get; } = acceptFinals;
}
