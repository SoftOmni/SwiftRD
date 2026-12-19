namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct MacroExpansionExpressions(FunctionCalls functions)
{
    public FunctionCalls Functions { get; } = functions;

    public FunctionCalls.LocalWhitespacePolicies WhitespacePolicies => Functions.WhitespacePolicies;
}
