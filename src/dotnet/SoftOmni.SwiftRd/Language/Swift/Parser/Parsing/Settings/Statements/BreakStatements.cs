using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct BreakStatements(GeneralStatementSettings generalStatementSettings, BreakStatements.LocalWhitespacePolicies whitespacePolicies)
{
    public GeneralStatementSettings GeneralStatementSettings { get; } = generalStatementSettings;
    
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy breakToLabelPolicy)
    {
        public WhitespacePolicy BreakToLabelPolicy { get; } = breakToLabelPolicy;
    }
}
