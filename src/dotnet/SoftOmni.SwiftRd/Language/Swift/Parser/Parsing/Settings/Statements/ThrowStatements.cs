using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct ThrowStatements(
    GeneralStatementSettings generalStatementSettings,
    bool allowMissingExpression,
    ThrowStatements.LocalWhitespacePolicies whitespacePolicies)
{
    public GeneralStatementSettings GeneralStatementSettings { get; } = generalStatementSettings;

    public bool AllowMissingExpression { get; } = allowMissingExpression;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy throwToExpressionPolicy)
    {
        public WhitespacePolicy ThrowToExpressionPolicy { get; } = throwToExpressionPolicy;
    }
}