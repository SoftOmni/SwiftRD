using JetBrains.DocumentModel.Impl;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.LeafNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.NodeTypes;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

public class ClosingSquareBracket : SwiftLeafNode<SwiftCompositeNode>, ISwiftPunctuator
{
    public const string Value = "]";
    
    internal ClosingSquareBracket(IEditableBuffer buffer) 
        : base(buffer)
    { }
    
    public ClosingSquareBracket()
        : base(new EditableBuffer(Value))
    { }

    public override NodeType NodeType => SwiftNodeTypes.ClosingSquareBracket;

    public string AsString => Value;

    public static ClosingSquareBracket Create()
    {
        return new ClosingSquareBracket(new EditableBuffer(Value));
    }
}
