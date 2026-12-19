using JetBrains.DocumentModel.Impl;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.LeafNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.NodeTypes;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

public class OpeningCurlyBrace : SwiftLeafNode<SwiftCompositeNode>, ISwiftPunctuator
{
    public const string Value = "{";
    
    internal OpeningCurlyBrace(IEditableBuffer buffer) 
        : base(buffer)
    { }
    
    public OpeningCurlyBrace()
        : base(new EditableBuffer(Value))
    { }

    public override NodeType NodeType => SwiftNodeTypes.OpeningCurlyBrace;

    public string AsString => Value;

    public static OpeningCurlyBrace Create()
    {
        return new OpeningCurlyBrace(new EditableBuffer(Value));
    }
}