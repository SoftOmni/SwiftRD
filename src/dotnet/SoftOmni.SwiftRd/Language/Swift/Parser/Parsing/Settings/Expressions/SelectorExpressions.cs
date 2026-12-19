namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct SelectorExpressions(IntrinsicFunctionCalls functions, bool nonConformantArgumentsCauseStop)
{
    public bool NonConformantArgumentsCauseStop { get; } = nonConformantArgumentsCauseStop;
    
    public IntrinsicFunctionCalls Functions { get; } = functions;

    public FunctionCalls.LocalWhitespacePolicies WhitespacePolicies => Functions.WhitespacePolicies;
}
