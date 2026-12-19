using System;
using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.ParenthesizedExpressions;

public class ParenthesizedExpression : SwiftCompositeNode, IParenthesizedExpression
{
    public OpeningParenthesis OpeningParenthesis { get; }

    public IExpression Expression { get; }

    public ClosingParenthesis ClosingParenthesis { get; }

    internal ParenthesizedExpression(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children, 
        OpeningParenthesis openingParenthesis, IExpression expression, ClosingParenthesis closingParenthesis)
        : base(buffer, children)
    {
        OpeningParenthesis = openingParenthesis;
        Expression = expression;
        ClosingParenthesis = closingParenthesis;
        
        ReturnType = UnknownType.Instance;
    }

    IReadOnlyExpression IReadOnlyParenthesizedExpression.Expression => Expression;

    public IType ReturnType { get; }

    IReadOnlyType IReadOnlyBaseExpression.ReturnType => ReturnType;

    public void ChangeExpression(IExpression newExpression)
    {
        throw new NotImplementedException();
    }
}
