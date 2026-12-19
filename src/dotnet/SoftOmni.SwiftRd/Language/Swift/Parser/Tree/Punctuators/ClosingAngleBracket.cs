using JetBrains.DocumentModel.Impl;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.LeafNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.NodeTypes;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

public class ClosingAngleBracket : SwiftLeafNode<SwiftCompositeNode>, ISwiftPunctuator
{
    public const string Value = ">";
    
    internal ClosingAngleBracket(IEditableBuffer buffer) 
        : base(buffer)
    { }
    
    public ClosingAngleBracket()
        : base(new EditableBuffer(Value))
    { }

    public override NodeType NodeType => SwiftNodeTypes.ClosingAngleBracket;

    public string AsString => Value;

    public static ClosingAngleBracket Create()
    {
        return new ClosingAngleBracket(new EditableBuffer(Value));
    }
}