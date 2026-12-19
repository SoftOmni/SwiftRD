using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.FunctionTypes.ThrowClauses;

public class SpecificTypeThrowsClause : SwiftCompositeNode, ISpecificTypeThrowsClause
{
    public Throws Throws { get; }

    public OpeningParenthesis OpeningParenthesis { get; }
    
    public IType ErrorType { get; }

    public ClosingParenthesis ClosingParenthesis { get; }
    
    internal SpecificTypeThrowsClause(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        Throws throws, OpeningParenthesis openingParenthesis, IType errorType, ClosingParenthesis closingParenthesis)
        : base(buffer, children)
    {
        Throws = throws;
        OpeningParenthesis = openingParenthesis;
        ErrorType = errorType;
        ClosingParenthesis = closingParenthesis;
    }

    IReadOnlyType IReadOnlySpecificTypeThrowsClause.ErrorType => ErrorType;

    public void ChangeErrorType(IType type)
    {
        int errorTypeIndex = ErrorType.ParentIndex;
        ErrorType.DetachFromParent();

        AttachChild(errorTypeIndex, type);
    }
}
