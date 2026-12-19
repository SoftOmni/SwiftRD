using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct WhileStatements(
    GeneralStatementSettings generalStatementsSettings,
    ConditionLists conditionLists,
    WhileStatements.LocalWhitespacePolicies whitespacePolicies)
{
    public GeneralStatementSettings GeneralStatementsSettings { get; } = generalStatementsSettings;

    public ConditionLists ConditionLists { get; } = conditionLists;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy whileToConditionListPolicy, WhitespacePolicy conditionListToBodyPolicy)
    {
        public WhitespacePolicy WhileToConditionListPolicy { get; } = whileToConditionListPolicy;

        public WhitespacePolicy ConditionListToBodyPolicy { get; } = conditionListToBodyPolicy;
    }
}
