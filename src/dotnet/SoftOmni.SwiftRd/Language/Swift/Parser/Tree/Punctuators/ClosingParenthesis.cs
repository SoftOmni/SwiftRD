using JetBrains.DocumentModel.Impl;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.LeafNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.NodeTypes;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

public class ClosingParenthesis : SwiftLeafNode<SwiftCompositeNode>, ISwiftPunctuator
{
    public const string Value = ")";
    
    internal ClosingParenthesis(IEditableBuffer buffer) 
        : base(buffer)
    { }
    
    public ClosingParenthesis()
        : base(new EditableBuffer(Value))
    { }

    public override NodeType NodeType => SwiftNodeTypes.ClosingParenthesis;

    public string AsString => Value;

    public static ClosingParenthesis Create()
    {
        return new ClosingParenthesis(new EditableBuffer(Value));
    }
}