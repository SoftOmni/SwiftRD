using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Initializers.Inits;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.ExplicitMemberExpressions.ArgumentNames;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.InitializerExpressions;

public interface IReadOnlyInitializerExpression : IReadOnlyPostfixExpression
{
    IReadOnlyPostfixExpression PostfixExpression { get; }
    
    Period Period { get; }
    
    Init Init { get; }
    
    OpeningParenthesis? OpeningParenthesis { get; }
    
    IReadOnlyArgumentNames? ArgumentNames { get; }
    
    ClosingParenthesis? ClosingParenthesis { get; }
}
