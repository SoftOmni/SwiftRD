using SoftOmni.SwiftRd.Language.Base.Interfaces.Constrained.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.LeafNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.InternalNode;

public interface ISwiftInternalNode<TSelf> :
    IInternalNode<ISwiftNodeFamily<TSelf>, TSelf, SwiftLeafNode<TSelf>>,
    ISwiftNode<TSelf>
    where TSelf : SwiftInternalNode<TSelf>;
    