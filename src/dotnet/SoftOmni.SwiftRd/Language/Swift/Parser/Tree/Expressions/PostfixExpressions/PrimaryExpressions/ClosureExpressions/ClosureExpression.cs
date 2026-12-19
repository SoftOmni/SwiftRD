using System;
using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.ClosureExpressions.ClosureSignatures;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.
    ClosureExpressions;

public class ClosureExpression : SwiftCompositeNode, IClosureExpression
{
    public OpeningCurlyBrace OpeningCurlyBrace { get; }
    
    public IAttributeGroup? AttributeGroup { get; }

    public IClosureSignature? Signature { get; }

    private readonly List<IStatement> _statements;

    public ClosingCurlyBrace ClosingCurlyBrace { get; }

    internal ClosureExpression(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        OpeningCurlyBrace openingCurlyBrace,
        List<IStatement> statements, ClosingCurlyBrace closingCurlyBrace)
        : base(buffer, children)
    {
        OpeningCurlyBrace = openingCurlyBrace;
        _statements = statements;
        ClosingCurlyBrace = closingCurlyBrace;
    }

    internal ClosureExpression(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        OpeningCurlyBrace openingCurlyBrace,
        IAttributeGroup? attributeGroup, List<IStatement> statements, ClosingCurlyBrace closingCurlyBrace)
        : base(buffer, children)
    {
        OpeningCurlyBrace = openingCurlyBrace;
        AttributeGroup = attributeGroup;
        _statements = statements;
        ClosingCurlyBrace = closingCurlyBrace;
    }

    internal ClosureExpression(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        OpeningCurlyBrace openingCurlyBrace,
        IClosureSignature? signature, List<IStatement> statements, ClosingCurlyBrace closingCurlyBrace)
        : base(buffer, children)
    {
        OpeningCurlyBrace = openingCurlyBrace;
        Signature = signature;
        _statements = statements;
        ClosingCurlyBrace = closingCurlyBrace;
    }

    internal ClosureExpression(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        OpeningCurlyBrace openingCurlyBrace,
        IAttributeGroup? attributeGroup, IClosureSignature? signature, List<IStatement> statements,
        ClosingCurlyBrace closingCurlyBrace)
        : base(buffer, children)
    {
        OpeningCurlyBrace = openingCurlyBrace;
        AttributeGroup = attributeGroup;
        Signature = signature;
        _statements = statements;
        ClosingCurlyBrace = closingCurlyBrace;
    }

    IReadOnlyAttributeGroup? IReadOnlyClosureExpression.AttributeGroup => AttributeGroup;

    IReadOnlyClosureSignature? IReadOnlyClosureExpression.Signature => Signature;

    public IReadOnlyList<IStatement> Statements => _statements;

    IReadOnlyList<IReadOnlyStatement> IReadOnlyClosureExpression.Statements => Statements;

    public IType ReturnType
    {
        get
        {
            if (Signature is IClauseBasedClosureSignature clauseBasedClosureSignature)
            {
                return clauseBasedClosureSignature.FunctionResult?.Type ?? UnknownType.Instance;
            }
            
            return UnknownType.Instance;
        }
    }

    IReadOnlyType IReadOnlyBaseExpression.ReturnType => ReturnType;

    public void SetAttributeGroupTo(IAttributeGroup? attributeGroup)
    {
        throw new NotImplementedException();
    }

    public void RemoveAttributeGroup()
    {
        throw new NotImplementedException();
    }

    public void SetClosureSignatureTo(IClosureSignature? closureSignature)
    {
        throw new NotImplementedException();
    }

    public void RemoveClosureSignature()
    {
        throw new NotImplementedException();
    }
}
