namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct IntrinsicFunctionCalls(
    FunctionCalls functionCalls,
    bool nonConformantArgumentFormsCauseStop,
    bool nonConformantArgumentValuesCauseStop,
    MaximumElementLimit maximumConsecutiveHashtagsBeforeParenthesis)
{
    public FunctionCalls FunctionCalls { get; } = functionCalls;
    
    public bool NonConformantArgumentFormsCauseStop { get; } = nonConformantArgumentFormsCauseStop;
    
    public bool NonConformantArgumentValuesCauseStop { get; } = nonConformantArgumentValuesCauseStop;

    public MaximumElementLimit MaximumConsecutiveHashtagsBeforeParenthesis { get; } =
        maximumConsecutiveHashtagsBeforeParenthesis;

    public FunctionCalls.LocalWhitespacePolicies WhitespacePolicies => FunctionCalls.WhitespacePolicies;
}
