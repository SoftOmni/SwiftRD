using System;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Identifiers;

public interface IReadOnlyUnmatchedHashtag : ISwiftNode<SwiftCompositeNode>
{
    IBuffer UnmatchedValue();

    string UnmatchedValueAsString();

    ReadOnlySpan<char> UnmatchedValueAsSpan();
}
