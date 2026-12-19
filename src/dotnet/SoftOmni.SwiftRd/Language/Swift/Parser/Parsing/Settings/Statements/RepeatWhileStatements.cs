using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct RepeatWhileStatements(
    GeneralStatementSettings generalStatementsSettings,
    bool allowNoCodeBlock,
    bool allowNoExpression,
    RepeatWhileStatements.LocalWhitespacePolicies whitespacePolicies)
{
    public GeneralStatementSettings GeneralStatementsSettings { get; } = generalStatementsSettings;
    
    public bool AllowNoCodeBlock { get; } = allowNoCodeBlock;
    
    public bool AllowNoExpression { get; } = allowNoExpression;
    
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy repeatToCodeBlockPolicy,
        WhitespacePolicy codeBlockToWhilePolicy,
        WhitespacePolicy repeatToWhilePolicy,
        WhitespacePolicy repeatToWhileOverallPolicy,
        WhitespacePolicy whileToExpressionPolicy)
    {
        public WhitespacePolicy RepeatToCodeBlockPolicy { get; } = repeatToCodeBlockPolicy;

        public WhitespacePolicy CodeBlockToWhilePolicy { get; } = codeBlockToWhilePolicy;

        public WhitespacePolicy RepeatToWhilePolicy { get; } = repeatToWhilePolicy;

        public WhitespacePolicy RepeatToWhileOverallPolicy { get; } = repeatToWhileOverallPolicy;

        public WhitespacePolicy WhileToExpressionPolicy { get; } = whileToExpressionPolicy;
    }
}
