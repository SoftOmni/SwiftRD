using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct DoStatements(
    GeneralStatementSettings generalStatementSettings,
    bool allowMissingDo,
    MaximumElementLimit throwsClauseLimit,
    MaximumElementLimit catchClauseLimit,
    bool allowFlippedPatternWhereClause,
    SwitchExpressions.SingleExpressionAfterWhereBehavior singleExpressionBeforeWhereBehaviorPolicy,
    SwitchExpressions.WhereClauseBeforeAndAfterPatternBehavior whereClauseBeforeAndAfterPatternBehaviorPolicy,
    SwitchExpressions.MultipleWhereClausesInCaseItemAfterPatternBehavior multipleWhereClausesInCaseItemAfterPatternBehaviorPolicy,
    bool commaInUnfinishedPatternTreatedAsCaseListComma,
    DoStatements.LocalWhitespacePolicies whitespacePolicies)
{
    public GeneralStatementSettings GeneralStatementSettings { get; } = generalStatementSettings;

    public bool AllowMissingDo { get; } = allowMissingDo;

    public MaximumElementLimit ThrowsClauseLimit { get; } = throwsClauseLimit;

    public MaximumElementLimit CatchClauseLimit { get; } = catchClauseLimit;

    public bool AllowFlippedPatternWhereClause { get; } = allowFlippedPatternWhereClause;

    public SwitchExpressions.SingleExpressionAfterWhereBehavior SingleExpressionBeforeWhereBehaviorPolicy { get; } = singleExpressionBeforeWhereBehaviorPolicy;

    public SwitchExpressions.WhereClauseBeforeAndAfterPatternBehavior WhereClauseBeforeAndAfterPatternBehaviorPolicy { get; } = whereClauseBeforeAndAfterPatternBehaviorPolicy;

    public SwitchExpressions.MultipleWhereClausesInCaseItemAfterPatternBehavior MultipleWhereClausesInCaseItemAfterPatternBehaviorPolicy { get; } = multipleWhereClausesInCaseItemAfterPatternBehaviorPolicy;

    public bool CommaInUnfinishedPatternTreatedAsCaseListComma { get; } = commaInUnfinishedPatternTreatedAsCaseListComma;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy caseToPatternPolicy,
        WhitespacePolicy whereToWhereAfterPatternPolicy,
        WhitespacePolicy whereToWhereBeforePatternPolicy,
        WhitespacePolicy whereToWhereAfterPatternOverallPolicy,
        WhitespacePolicy whereToWhereBeforePatternOverallPolicy,
        WhitespacePolicy whereToPatternPolicy,
        WhitespacePolicy patternToWherePolicy,
        WhitespacePolicy caseToCommaPolicy,
        WhitespacePolicy commaToCasePolicy)
    {
        public WhitespacePolicy CaseToPatternPolicy { get; } = caseToPatternPolicy;
        
        public WhitespacePolicy WhereToWhereAfterPatternPolicy { get; } = whereToWhereAfterPatternPolicy;
        
        public WhitespacePolicy WhereToWhereBeforePatternPolicy { get; } = whereToWhereBeforePatternPolicy;
        
        public WhitespacePolicy WhereToWhereAfterPatternOverallPolicy { get; } = whereToWhereAfterPatternOverallPolicy;
        
        public WhitespacePolicy WhereToWhereBeforePatternOverallPolicy { get; } = whereToWhereBeforePatternOverallPolicy;
        
        public WhitespacePolicy WhereToPatternPolicy { get; } = whereToPatternPolicy;
        
        public WhitespacePolicy PatternToWherePolicy { get; } = patternToWherePolicy;
        
        public WhitespacePolicy CaseToCommaPolicy { get; } = caseToCommaPolicy;
        
        public WhitespacePolicy CommaToCasePolicy { get; } = commaToCasePolicy;
    }
}
