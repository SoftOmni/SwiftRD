using JetBrains.DocumentModel.Impl;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.LeafNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.NodeTypes;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

public class OpeningSquareBracket : SwiftLeafNode<SwiftCompositeNode>, ISwiftPunctuator
{
    public const string Value = "[";
    
    internal OpeningSquareBracket(IEditableBuffer buffer) 
        : base(buffer)
    { }
    
    public OpeningSquareBracket()
        : base(new EditableBuffer(Value))
    { }

    public override NodeType NodeType => SwiftNodeTypes.OpeningSquareBracket;

    public string AsString => Value;

    public static OpeningSquareBracket Create()
    {
        return new OpeningSquareBracket(new EditableBuffer(Value));
    }
}
