using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes;

public class BalancedToken : SwiftCompositeNode, IBalancedToken
{
    public ISwiftNode<SwiftCompositeNode> Element { get; }

    internal BalancedToken(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children, ISwiftNode<SwiftCompositeNode> element)
        : base(buffer, children)
    {
        Element = element;
    }
}
