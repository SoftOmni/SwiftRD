namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct Enums(
        DeclarationWithMembers generalSettings,
        bool allowMingledRawValueAndUnionCases,
        bool allowIndirectInRawValueCases
    )
{
    public DeclarationWithMembers GeneralSettings { get; } = generalSettings;
    
    public bool AllowMingledRawValueAndUnionCases { get; } = allowMingledRawValueAndUnionCases;

    public bool AllowIndirectInRawValueCases { get; } = allowIndirectInRawValueCases;
}
