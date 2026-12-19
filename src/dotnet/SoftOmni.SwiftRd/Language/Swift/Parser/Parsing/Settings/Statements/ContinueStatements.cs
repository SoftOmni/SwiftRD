using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public struct ContinueStatements(GeneralStatementSettings generalStatementSettings, ContinueStatements.LocalWhitespacePolicies whitespacePolicies)
{
    public GeneralStatementSettings GeneralStatementSettings { get; } = generalStatementSettings;
    
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy breakToLabelPolicy)
    {
        public WhitespacePolicy BreakToLabelPolicy { get; } = breakToLabelPolicy;
    }
}
