using JetBrains.DocumentModel.Impl;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.LeafNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.NodeTypes;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

public class OpeningAngleBracket : SwiftLeafNode<SwiftCompositeNode>, ISwiftPunctuator
{
    public const string Value = "<";
    
    internal OpeningAngleBracket(IEditableBuffer buffer) 
        : base(buffer)
    { }
    
    public OpeningAngleBracket()
        : base(new EditableBuffer(Value))
    { }

    public override NodeType NodeType => SwiftNodeTypes.OpeningAngleBracket;
    
    public string AsString => Value;

    public static OpeningAngleBracket Create()
    {
        return new OpeningAngleBracket(new EditableBuffer(Value));
    }
}
