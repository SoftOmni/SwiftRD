using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.ErrorNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree;

public class BadElement : SwiftErrorLeafNode<SwiftCompositeNode>
{
    internal BadElement(IEditableBuffer underlyingBuffer)
        : base(underlyingBuffer, GenerateMessage())
    { }

    private static string GenerateMessage()
    {
        return "element made of illegal characters";
    }    
}
