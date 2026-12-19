using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct IfStatements(
    GeneralStatementSettings generalStatementsSettings,
    IfExpressions ifExpressions)
{
    public GeneralStatementSettings GeneralStatementSettings { get; } = generalStatementsSettings;

    public IfExpressions IfExpressions { get; } = ifExpressions;

    public IfExpressions.LocalWhitespacePolicies LocalWhitespacePolicies => IfExpressions.WhitespacePolicies;
}
