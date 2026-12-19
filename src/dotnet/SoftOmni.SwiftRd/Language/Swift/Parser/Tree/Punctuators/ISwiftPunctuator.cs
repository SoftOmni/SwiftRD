using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

public interface ISwiftPunctuator : ISwiftNode<SwiftCompositeNode>
{
    public string AsString { get; }
}