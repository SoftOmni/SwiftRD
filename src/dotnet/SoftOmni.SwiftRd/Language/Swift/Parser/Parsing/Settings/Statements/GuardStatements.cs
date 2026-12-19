using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct GuardStatements(
    GeneralStatementSettings generalStatementSettings,
    ConditionLists conditionListSettings,
    bool allowMissingConditionList,
    bool allowMissingCodeBlock,
    bool includeFollowupCodeBlockIfElseIsMissing)
{
    public GeneralStatementSettings GeneralStatementSettings { get; } = generalStatementSettings;
    
    public ConditionLists ConditionListSettings { get; } = conditionListSettings;
    
    public bool AllowMissingConditionList { get; } = allowMissingConditionList;
    
    public bool AllowMissingCodeBlock { get; } = allowMissingCodeBlock;
    
    public bool IncludeFollowupCodeBlockIfElseIsMissing { get; } = includeFollowupCodeBlockIfElseIsMissing;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy guardToConditionListPolicy,
        WhitespacePolicy conditionListToElsePolicy,
        WhitespacePolicy guardToElsePolicy,
        WhitespacePolicy guardToElseOverallPolicy,
        WhitespacePolicy elseToCodeBlockPolicy,
        WhitespacePolicy conditionToCodeBlockPolicy,
        WhitespacePolicy guardToCodeBlockPolicy)
    {
        public WhitespacePolicy GuardToConditionListPolicy { get; } = guardToConditionListPolicy;
        
        public WhitespacePolicy ConditionListToElsePolicy { get; } = conditionListToElsePolicy;
        
        public WhitespacePolicy GuardToElsePolicy { get; } = guardToElsePolicy;
        
        public WhitespacePolicy GuardToElseOverallPolicy { get; } = guardToElseOverallPolicy;
        
        public WhitespacePolicy ElseToCodeBlockPolicy { get; } = elseToCodeBlockPolicy;
        
        public WhitespacePolicy ConditionToCodeBlockPolicy { get; } = conditionToCodeBlockPolicy;
        
        public WhitespacePolicy GuardToCodeBlockPolicy { get; } = guardToCodeBlockPolicy;
    }
}
