using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct CompileTimeDiagnosticStatement(
    GeneralStatementSettings generalStatementSettings,
    IntrinsicFunctionCalls functionSettings)
{
    public GeneralStatementSettings GeneralStatementSettings { get; } = generalStatementSettings;

    public IntrinsicFunctionCalls FunctionSettings { get; } = functionSettings;

    public FunctionCalls.LocalWhitespacePolicies WhitespacePolicies => FunctionSettings.WhitespacePolicies;
}
