using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.ExplicitMemberExpressions.ArgumentNames;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Identifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.ExplicitMemberExpressions;

public interface IReadOnlyExplicitMemberExpressionFunctionMember : IReadOnlyExplicitMemberExpression
{
    Period Period { get; }
    
    IReadOnlyIdentifier FunctionName { get; }
    
    OpeningParenthesis OpeningParenthesis { get; }
    
    IReadOnlyArgumentNames ArgumentNames { get; }
    
    ClosingParenthesis ClosingParenthesis { get; }
}

