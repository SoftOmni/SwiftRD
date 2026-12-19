using System;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct SwitchExpressions
{
    public bool AllowMissingSwitchExpression { get; }

    public bool AllowFlippedPatternWhereClause { get; }

    public BracePolicy SwitchExpressionBracesPolicy { get; }

    public SingleExpressionAfterWhereBehavior SingleExpressionBeforeWhereBehaviorPolicy { get; }

    public WhereClauseBeforeAndAfterPatternBehavior WhereClauseBeforeAndAfterPatternBehaviorPolicy { get; }

    public MultipleWhereClausesInCaseItemAfterPatternBehavior MultipleWhereClausesInCaseItemAfterPatternBehaviorPolicy { get; }

    public bool CommaInUnfinishedPatternTreatedAsCaseListComma { get; }

    public LocalWhitespacePolicies WhitespacePolicies { get; }

    public SwitchExpressions(bool allowMissingSwitchExpression, bool allowFlippedPatternWhereClause,
        BracePolicy switchExpressionBracesPolicy,
        SingleExpressionAfterWhereBehavior singleExpressionAfterWhereBehavior,
        WhereClauseBeforeAndAfterPatternBehavior whereClauseBeforeAndAfterPatternBehaviorPolicy, MaximumElementLimit maximumWhereClausesAfterPattern,
        MultipleWhereClausesInCaseItemAfterPatternBehavior multipleWhereClausesInCaseItemAfterPatternBehaviorPolicy,
        bool commaInUnfinishedPatternTreatedAsCaseListComma,
        LocalWhitespacePolicies whitespacePolicies 
    )
    {
        if (maximumWhereClausesAfterPattern.IsNotAllowed())
        {
            throw new ArgumentException("A single where clause after a pattern is always allowed. You set your limit to no where clauses allowed",
                nameof(maximumWhereClausesAfterPattern));
        }

        AllowMissingSwitchExpression = allowMissingSwitchExpression;
        AllowFlippedPatternWhereClause = allowFlippedPatternWhereClause;
        SwitchExpressionBracesPolicy = switchExpressionBracesPolicy;
        SingleExpressionBeforeWhereBehaviorPolicy = singleExpressionAfterWhereBehavior;
        WhereClauseBeforeAndAfterPatternBehaviorPolicy = whereClauseBeforeAndAfterPatternBehaviorPolicy;
        MultipleWhereClausesInCaseItemAfterPatternBehaviorPolicy = multipleWhereClausesInCaseItemAfterPatternBehaviorPolicy;
        CommaInUnfinishedPatternTreatedAsCaseListComma = commaInUnfinishedPatternTreatedAsCaseListComma;
        WhitespacePolicies = whitespacePolicies;
    }

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy attributesToCasePolicy,
        WhitespacePolicy caseToPatternPolicy,
        WhitespacePolicy whereToWhereAfterPatternPolicy,
        WhitespacePolicy whereToWhereBeforePatternPolicy,
        WhitespacePolicy whereToWhereAfterPatternOverallPolicy,
        WhitespacePolicy whereToWhereBeforePatternOverallPolicy,
        WhitespacePolicy whereToPatternPolicy,
        WhitespacePolicy patternToWherePolicy,
        WhitespacePolicy caseToCommaPolicy,
        WhitespacePolicy commaToCasePolicy,
        WhitespacePolicy conditionalCompilationPreToSwitchElementPolicy,
        WhitespacePolicy conditionalCompilationPostToSwitchElementPolicy,
        WhitespacePolicy conditionalCompilationOverallElementsPolicy)
    {
        public WhitespacePolicy AttributesToCasePolicy { get; } = attributesToCasePolicy;
        
        public WhitespacePolicy CaseToPatternPolicy { get; } = caseToPatternPolicy;
        
        public WhitespacePolicy WhereToWhereAfterPatternPolicy { get; } = whereToWhereAfterPatternPolicy;
        
        public WhitespacePolicy WhereToWhereBeforePatternPolicy { get; } = whereToWhereBeforePatternPolicy;
        
        public WhitespacePolicy WhereToWhereAfterPatternOverallPolicy { get; } = whereToWhereAfterPatternOverallPolicy;
        
        public WhitespacePolicy WhereToWhereBeforePatternOverallPolicy { get; } = whereToWhereBeforePatternOverallPolicy;
        
        public WhitespacePolicy WhereToPatternPolicy { get; } = whereToPatternPolicy;
        
        public WhitespacePolicy PatternToWherePolicy { get; } = patternToWherePolicy;
        
        public WhitespacePolicy CaseToCommaPolicy { get; } = caseToCommaPolicy;
        
        public WhitespacePolicy CommaToCasePolicy { get; } = commaToCasePolicy;
        
        public WhitespacePolicy ConditionalCompilationPreToSwitchElementPolicy { get; } = conditionalCompilationPreToSwitchElementPolicy;
        
        public WhitespacePolicy ConditionalCompilationPostToSwitchElementPolicy { get; } = conditionalCompilationPostToSwitchElementPolicy;
        
        public WhitespacePolicy ConditionalCompilationOverallElementsPolicy { get; } = conditionalCompilationOverallElementsPolicy;
    }

    public enum SingleExpressionAfterWhereBehavior
    {
        TreatAsPattern,
        TreatAsWhereExpression
    }

    public enum WhereClauseBeforeAndAfterPatternBehavior
    {
        ConsiderWhereClauseFirstBeforeIfHasExpressionNotConsideredPattern,
        ConsiderWhereClauseFirstBeforeAlways,
        ConsiderWhereClauseLastBeforeIfHasExpressionNotConsideredPattern,
        ConsiderWhereClauseLastBeforeAlways,
        ConsiderWhereClauseFollowingPattern
    }

    public enum MultipleWhereClausesInCaseItemAfterPatternBehavior
    {
        TreatAllInLimitAsPartOfCaseFollowupsAsSeparateCases,
        TreatAllInLimitAsPartOfCaseFollowupsAsEndingSwitchStatement
    }
}
