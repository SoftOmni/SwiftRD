using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct ArrayAndDictionaryLiterals(
    BracePolicy bracePolicy,
    bool allowLeadingComma,
    MaximumElementLimit maximumColonLimit,
    ArrayAndDictionaryLiterals.LocalWhitespacePolicies whitespacePolicies)
{
    public BracePolicy BracePolicy { get; } = bracePolicy;

    public bool AllowLeadingComma { get; } = allowLeadingComma;

    public MaximumElementLimit MaximumColonLimit { get; } = maximumColonLimit;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy curlyToExpression,
        WhitespacePolicy expressionToCurly,
        WhitespacePolicy expressionToExpression,
        WhitespacePolicy expressionToExpressionThroughCommaOverall,
        WhitespacePolicy expressionToExpressionThroughColonOverall)
    {
        public WhitespacePolicy CurlyToExpression { get; } = curlyToExpression;

        public WhitespacePolicy ExpressionToCurly { get; } = expressionToCurly;

        public WhitespacePolicy ExpressionToExpression { get; } = expressionToExpression;

        public WhitespacePolicy ExpressionToExpressionThroughCommaOverall { get; } = expressionToExpressionThroughCommaOverall;

        public WhitespacePolicy ExpressionToExpressionThroughColonOverall { get; } = expressionToExpressionThroughColonOverall;
    }
}
