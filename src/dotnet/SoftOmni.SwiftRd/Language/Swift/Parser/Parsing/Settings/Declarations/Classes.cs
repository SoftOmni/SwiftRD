using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct Classes(DeclarationWithMembers generalSettings)
{
    public DeclarationWithMembers GeneralSettings { get; } = generalSettings;
    
    public readonly struct WhitespaceSettings
    {
        public WhitespacePolicy ClassToFinal { get; }
    }
}
