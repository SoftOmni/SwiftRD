using System;
using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Initializers.Inits;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.ExplicitMemberExpressions.ArgumentNames;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.InitializerExpressions;

public class InitializerExpression : SwiftCompositeNode, IInitializerExpression
{
    public IPostfixExpression PostfixExpression { get; }

    public Period Period { get; }

    public Init Init { get; }

    public OpeningParenthesis? OpeningParenthesis { get; }

    public IArgumentNames? ArgumentNames { get; }

    public ClosingParenthesis? ClosingParenthesis { get; }

    internal InitializerExpression(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        IPostfixExpression postfixExpression, Period period, Init init)
        : base(buffer, children)
    {
        PostfixExpression = postfixExpression;
        Period = period;
        Init = init;

        ReturnType = UnknownType.Instance;
    }
    
    internal InitializerExpression(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        IPostfixExpression postfixExpression, Period period, Init init,
        OpeningParenthesis openingParenthesis, IArgumentNames argumentNames, ClosingParenthesis closingParenthesis)
        : base(buffer, children)
    {
        PostfixExpression = postfixExpression;
        Period = period;
        Init = init;
        
        OpeningParenthesis = openingParenthesis;
        ArgumentNames = argumentNames;
        ClosingParenthesis = closingParenthesis;
        
        ReturnType = UnknownType.Instance;
    }

    IReadOnlyPostfixExpression IReadOnlyInitializerExpression.PostfixExpression => PostfixExpression;

    IReadOnlyArgumentNames? IReadOnlyInitializerExpression.ArgumentNames => ArgumentNames;

    public IType ReturnType { get; }

    IReadOnlyType IReadOnlyBaseExpression.ReturnType => ReturnType;

    public void ChangePostfixExpression(IPostfixExpression newPostfixExpression)
    {
        throw new NotImplementedException();
    }

    public void RemoveArgumentNames()
    {
        throw new NotImplementedException();
    }

    public void SetArgumentNamesTo(IArgumentNames? newArgumentNames)
    {
        throw new NotImplementedException();
    }
}
