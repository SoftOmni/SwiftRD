using JetBrains.DocumentModel.Impl;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.LeafNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.NodeTypes;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

public class OpeningParenthesis : SwiftLeafNode<SwiftCompositeNode>, ISwiftPunctuator
{
    public const string Value = "(";
    
    internal OpeningParenthesis(IEditableBuffer buffer) 
        : base(buffer)
    { }
    
    public OpeningParenthesis()
        : base(new EditableBuffer(Value))
    { }

    public override NodeType NodeType => SwiftNodeTypes.OpeningParenthesis;

    public string AsString => Value;

    public static OpeningParenthesis Create()
    {
        return new OpeningParenthesis(new EditableBuffer(Value));
    }
}
