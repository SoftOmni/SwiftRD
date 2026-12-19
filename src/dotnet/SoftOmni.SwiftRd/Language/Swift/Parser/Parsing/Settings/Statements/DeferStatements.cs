using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct DeferStatements(
    GeneralStatementSettings generalStatementSettings,
    bool allowMissingCodeBlock,
    bool nextSingleExpressionIsConsideredCodeBlock,
    DeferStatements.LocalWhitespacePolicies whitespacePolicies)
{
    public GeneralStatementSettings GeneralStatementSettings { get; } = generalStatementSettings;
    
    public bool AllowMissingCodeBlock { get; } = allowMissingCodeBlock;
    
    public bool NextSingleExpressionIsConsideredCodeBlock { get; } = nextSingleExpressionIsConsideredCodeBlock;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy deferToCodeBlockPolicy)
    {
        public WhitespacePolicy DeferToCodeBlockPolicy { get; } = deferToCodeBlockPolicy;
    }
}