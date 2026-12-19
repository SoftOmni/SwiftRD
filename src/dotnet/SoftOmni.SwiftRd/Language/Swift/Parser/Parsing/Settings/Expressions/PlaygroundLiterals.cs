namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct PlaygroundLiterals(
    IntrinsicFunctionCalls functionSettings)
{
    public IntrinsicFunctionCalls FunctionSettings { get; } = functionSettings;

    public FunctionCalls.LocalWhitespacePolicies WhitespacePolicies => FunctionSettings.WhitespacePolicies;
}
