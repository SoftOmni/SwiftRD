using System;
using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.FunctionCallExpressions.Arguments;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.
    KeyPathStringExpressions;

public class KeyPathStringExpression : SwiftCompositeNode, IKeyPathStringExpression
{
    public KeyPathKeyword KeyPathKeyword { get; }

    public OpeningParenthesis OpeningParenthesis { get; }

    public IExpression Expression { get; }

    public ClosingParenthesis ClosingParenthesis { get; }

    internal KeyPathStringExpression(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        KeyPathKeyword keyPathKeyword, OpeningParenthesis openingParenthesis, IExpression expression,
        ClosingParenthesis closingParenthesis)
        : base(buffer, children)
    {
        KeyPathKeyword = keyPathKeyword;
        OpeningParenthesis = openingParenthesis;
        Expression = expression;
        ClosingParenthesis = closingParenthesis;
        
        ReturnType = UnknownType.Instance;
    }

    IReadOnlyExpression IReadOnlyKeyPathStringExpression.Expression => Expression;

    public IType ReturnType { get; }

    IReadOnlyType IReadOnlyBaseExpression.ReturnType => ReturnType;

    public IFunctionCallArgumentList GenerateEquivalentFunctionCallArgumentList()
    {
        throw new NotImplementedException();
    }

    public void ChangeExpression(IExpression newExpression)
    {
        throw new NotImplementedException();
    }
}
