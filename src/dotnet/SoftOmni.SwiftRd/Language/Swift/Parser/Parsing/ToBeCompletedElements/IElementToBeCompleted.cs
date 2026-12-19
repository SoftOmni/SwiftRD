using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements;

public interface IElementToBeCompleted
{
    public IEditableBuffer Buffer { get; }
    
    public List<ISwiftNode<SwiftCompositeNode>> Children { get; }
}
