using JetBrains.DocumentModel.Impl;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.LeafNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.NodeTypes;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

public class ClosingCurlyBrace : SwiftLeafNode<SwiftCompositeNode>, ISwiftPunctuator
{
    public const string Value = "}";
    
    internal ClosingCurlyBrace(IEditableBuffer buffer) 
        : base(buffer)
    { }
    
    public ClosingCurlyBrace()
        : base(new EditableBuffer(Value))
    { }

    public override NodeType NodeType => SwiftNodeTypes.ClosingCurlyBrace;

    public string AsString => Value;

    public static ClosingCurlyBrace Create()
    {
        return new ClosingCurlyBrace(new EditableBuffer(Value));
    }
}