using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct AvailabilityConditions(
    GeneralStatementSettings generalStatementSettings,
    IntrinsicFunctionCalls functionSettings,
    bool nonConformantStarArgumentCausesStop,
    bool unknownPlatformConsideredValid,
    bool allowIndefiniteVersionFields,
    bool allowTrailingVersionFieldPeriod,
    bool allowLeadingTrailingVersionFieldPeriod)
{
    public GeneralStatementSettings GeneralStatementSettings { get; } = generalStatementSettings;

    public IntrinsicFunctionCalls FunctionSettings { get; } = functionSettings;
    
    public bool NonConformantStarArgumentCausesStop { get; } = nonConformantStarArgumentCausesStop;
    
    public bool UnknownPlatformConsideredValid { get; } = unknownPlatformConsideredValid;

    public bool AllowIndefiniteVersionFields { get; } = allowIndefiniteVersionFields;

    public bool AllowTrailingVersionFieldPeriod { get; } = allowTrailingVersionFieldPeriod;

    public bool AllowLeadingTrailingVersionFieldPeriod { get; } = allowLeadingTrailingVersionFieldPeriod;

    public FunctionCalls.LocalWhitespacePolicies WhitespacePolicies => FunctionSettings.WhitespacePolicies;
}
