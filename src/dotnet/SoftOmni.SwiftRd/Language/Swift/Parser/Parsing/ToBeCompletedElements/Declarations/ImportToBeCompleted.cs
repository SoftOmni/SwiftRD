using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Comments;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Imports;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements.Declarations;

public class ImportToBeCompleted : ElementToBeCompleted
{
    public enum State
    {
        AfterImport
    }

    public ImportToBeCompleted(IEditableBuffer buffer)
        : base(buffer)
    { }

    public ImportToBeCompleted(IEditableBuffer buffer, AttributeGroup? attributeGroup)
        : base(buffer)
    {
        Attributes = attributeGroup;
    }

    public ImportToBeCompleted(IEditableBuffer buffer, List<ISwiftNode<SwiftCompositeNode>> children)
        : base(buffer, children)
    { }

    public ImportToBeCompleted(IEditableBuffer buffer, List<ISwiftNode<SwiftCompositeNode>> children,
        AttributeGroup? attributeGroup)
        : base(buffer, children)
    {
        Attributes = attributeGroup;
    }

    public bool IsComplete => ImportDeclaration is not null;

    public AttributeGroup? Attributes { get; internal set; }

    public Import? MainImport { get; internal set; }

    public IImportDeclaration? ImportDeclaration { get; internal set; }

    public bool ContainsOnlyWhitespaceAndCommentsAfterIndex(int index, bool whitespaceIncludesNewlines = false)
    {
        while (index < Children.Count && IsValidNode(Children[index]))
        {
            index++;
        }

        return index == Children.Count;

        bool IsValidNode(ISwiftNode<SwiftCompositeNode> node)
        {
            return node is IReadOnlyWhitespaceSequence || node is ICommentNode ||
                   (whitespaceIncludesNewlines && node is IReadOnlyNewLine);
        }
    }
}