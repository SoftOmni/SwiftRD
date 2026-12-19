namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct Variables(PropertyPolicies propertyPolicies)
{
    public PropertyPolicies PropertyPolicies { get; } = propertyPolicies;

    public bool AllowMissingKeyword => PropertyPolicies.AllowMissingKeyword;

    public bool AllowMissingName => PropertyPolicies.AllowMissingName;

    public bool AllowMultipleCommaSeparatedInitializers => PropertyPolicies.MaximumMultipleCommaSeparatedInitializersLimit.IsAllowed();

    public MaximumElementLimit MaximumBlockLimit => PropertyPolicies.MaximumBlockLimit;
    
    public MaximumElementLimit MaximumGetterSetterBlocksLimit => PropertyPolicies.MaximumGetterSetterBlocksLimit;
    
    public MaximumElementLimit MaximumGetterSetterKeywordBlocksLimit => PropertyPolicies.MaximumGetterSetterKeywordBlocksLimit;
    
    public MaximumElementLimit MaximumWillSetDidSetBlocksLimit => PropertyPolicies.MaximumWillSetDidSetBlocksLimit;

    public PropertyPolicies.WhitespacePolicies WhitespacePolicy => PropertyPolicies.WhitespacePolicy;
}
