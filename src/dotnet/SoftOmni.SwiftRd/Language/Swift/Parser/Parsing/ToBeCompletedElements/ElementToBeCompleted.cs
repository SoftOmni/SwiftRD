using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements;

public abstract class ElementToBeCompleted(IEditableBuffer buffer, List<ISwiftNode<SwiftCompositeNode>> children)
    : IElementToBeCompleted
{
    protected ElementToBeCompleted(IEditableBuffer buffer)
        : this(buffer, [])
    { }

    public IEditableBuffer Buffer { get; } = buffer;

    public List<ISwiftNode<SwiftCompositeNode>> Children { get; } = children;
}
