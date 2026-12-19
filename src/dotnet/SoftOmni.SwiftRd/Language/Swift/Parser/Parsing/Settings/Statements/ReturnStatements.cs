using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct ReturnStatements(GeneralStatementSettings generalStatementSettings, ReturnStatements.LocalWhitespacePolicies whitespacePolicies)
{
    public GeneralStatementSettings GeneralStatementSettings { get; } = generalStatementSettings;
    
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy returnToExpressionPolicy)
    {
        public WhitespacePolicy ReturnToExpressionPolicy { get; } = returnToExpressionPolicy;
    }
}
