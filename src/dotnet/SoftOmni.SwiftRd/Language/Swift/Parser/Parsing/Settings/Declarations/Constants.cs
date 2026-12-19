namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct Constants(PropertyPolicies propertyPolicies)
{
    public bool AllowKotlinStyleLet { get; }
    
    public bool AllowJavaStyleFinal { get; }
    
    public bool AllowCStyleConst { get; }
    
    public PropertyPolicies PropertyPolicies { get; } = propertyPolicies;
}
