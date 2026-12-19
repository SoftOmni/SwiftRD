namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct UnknownMemberWithDeclaration(DeclarationWithMembers generalSettings)
{
    public DeclarationWithMembers GeneralSettings { get; } = generalSettings;
}