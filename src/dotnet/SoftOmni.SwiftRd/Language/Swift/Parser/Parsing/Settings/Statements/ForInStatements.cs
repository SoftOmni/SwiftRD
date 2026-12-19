using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct ForInStatements(
    GeneralStatementSettings generalStatementsSettings,
    bool allowTraditionalCStyleForLoops,
    BracePolicy traditionalCStyleForLoopsBracePolicy,
    bool allowMissingForKeyword,
    bool allowMissingPattern,
    MaximumElementLimit caseKeywordsPriorToInKeywordLimit,
    MaximumElementLimit caseKeywordsAfterToInKeywordLimit,
    bool allowWhereClauseBeforeInKeyword,
    bool allowWhereClauseBetweenInKeywordAndExpression,
    bool allowMultipleWhereClauses,
    bool allowEmptyExpressions,
    ForInStatements.LocalWhitespacePolicies whitespacePolicies)
{
    public GeneralStatementSettings GeneralStatementsSettings { get; } = generalStatementsSettings;

    public bool AllowTraditionalCStyleForLoops { get; } = allowTraditionalCStyleForLoops;

    public BracePolicy TraditionalCStyleForLoopsBracePolicy { get; } = traditionalCStyleForLoopsBracePolicy;

    public bool AllowMissingForKeyword { get; } = allowMissingForKeyword;

    public bool AllowMissingPattern { get; } = allowMissingPattern;

    public MaximumElementLimit CaseKeywordsPriorToInKeywordLimit { get; } = caseKeywordsPriorToInKeywordLimit;

    public MaximumElementLimit CaseKeywordsAfterToInKeywordLimit { get; } = caseKeywordsAfterToInKeywordLimit;

    public bool AllowWhereClauseBeforeInKeyword { get; } = allowWhereClauseBeforeInKeyword;

    public bool AllowWhereClauseBetweenInKeywordAndExpression { get; } = allowWhereClauseBetweenInKeywordAndExpression;
    
    public bool AllowMultipleWhereClauses { get; } = allowMultipleWhereClauses;

    public bool AllowEmptyExpressions { get; } = allowEmptyExpressions;
    
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy forToCaseKeywordPolicy,
        WhitespacePolicy forToPatternPolicy,
        WhitespacePolicy caseKeywordToPatternPolicy,
        WhitespacePolicy caseKeywordToPatternOverallPolicy,
        WhitespacePolicy patternToInKeywordPolicy,
        WhitespacePolicy inKeywordToExpressionPolicy,
        WhitespacePolicy inKeywordToImmediateWhereClausePolicy,
        WhitespacePolicy inKeywordToImmediateCodeBlockPolicy,
        WhitespacePolicy whereClauseToExpressionPolicy,
        WhitespacePolicy expressionToWhereClausePolicy,
        WhitespacePolicy whereClauseToWhereClausePolicy,
        WhitespacePolicy expressionToBodyPolicy,
        WhitespacePolicy whereClauseToBodyPolicy)
    {
        public WhitespacePolicy ForToCaseKeywordPolicy { get; } = forToCaseKeywordPolicy;

        public WhitespacePolicy ForToPatternPolicy { get; } = forToPatternPolicy;

        public WhitespacePolicy CaseKeywordToPatternPolicy { get; } = caseKeywordToPatternPolicy;

        public WhitespacePolicy CaseKeywordToPatternOverallPolicy { get; } = caseKeywordToPatternOverallPolicy;

        public WhitespacePolicy PatternToInKeywordPolicy { get; } = patternToInKeywordPolicy;

        public WhitespacePolicy InKeywordToExpressionPolicy { get; } = inKeywordToExpressionPolicy;

        public WhitespacePolicy InKeywordToImmediateWhereClausePolicy { get; } = inKeywordToImmediateWhereClausePolicy;

        public WhitespacePolicy InKeywordToImmediateCodeBlockPolicy { get; } = inKeywordToImmediateCodeBlockPolicy;

        public WhitespacePolicy WhereClauseToExpressionPolicy { get; } = whereClauseToExpressionPolicy;

        public WhitespacePolicy ExpressionToWhereClausePolicy { get; } = expressionToWhereClausePolicy;

        public WhitespacePolicy WhereClauseToWhereClausePolicy { get; } = whereClauseToWhereClausePolicy;

        public WhitespacePolicy ExpressionToBodyPolicy { get; } = expressionToBodyPolicy;

        public WhitespacePolicy WhereClauseToBodyPolicy { get; } = whereClauseToBodyPolicy;
    }
}
