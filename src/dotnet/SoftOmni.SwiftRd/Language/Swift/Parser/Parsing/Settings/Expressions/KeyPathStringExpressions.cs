namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct KeyPathStringExpressions(IntrinsicFunctionCalls functions)
{
    public IntrinsicFunctionCalls Functions { get; } = functions;

    public FunctionCalls.LocalWhitespacePolicies WhitespacePolicies => Functions.WhitespacePolicies;
}
