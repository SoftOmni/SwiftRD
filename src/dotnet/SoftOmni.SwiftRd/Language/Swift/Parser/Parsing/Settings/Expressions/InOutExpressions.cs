using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct InOutExpressions(
    PrimaryExpressions primaryExpressionsSettings,
    bool acceptInfixExpressionInPlaceOfPrimaryExpression,
    bool acceptPostfixExpressionInPlaceOfPrimaryExpression,
    InOutExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public PrimaryExpressions PrimaryExpressionsSettings { get; } = primaryExpressionsSettings;
    
    public bool AcceptInfixExpressionInPlaceOfPrimaryExpression { get; } = acceptInfixExpressionInPlaceOfPrimaryExpression;

    public bool AcceptPostfixExpressionInPlaceOfPrimaryExpression { get; } = acceptPostfixExpressionInPlaceOfPrimaryExpression;
    
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy ampersandToExpressionPolicy)
    {
        public WhitespacePolicy AmpersandToExpressionPolicy { get; } = ampersandToExpressionPolicy;
    }
}
