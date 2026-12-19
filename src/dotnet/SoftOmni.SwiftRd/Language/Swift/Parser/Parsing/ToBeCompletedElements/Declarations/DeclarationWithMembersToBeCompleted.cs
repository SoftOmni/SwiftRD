using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Keywords;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements.Declarations;

public class DeclarationWithMembersToBeCompleted : ElementToBeCompleted
{
    public enum State
    {
        InHead,
        InBoy
    }

    public enum Kind
    {
        Unknown,
        Class,
        Structure,
        Protocol,
        Actor,
        Extension,
    }

    public DeclarationWithMembersToBeCompleted(IEditableBuffer buffer)
        : base(buffer)
    { }

    public DeclarationWithMembersToBeCompleted(IEditableBuffer buffer, List<ISwiftNode<SwiftCompositeNode>> children)
        : base(buffer, children)
    { }

    public State CurrentState { get; internal set; }

    public Kind KindInformation { get; internal set; }

    public bool FirstNameSeen { get; internal set; }
    
    public List<AttributeGroup> AttributeGroups { get; internal set; } = [];

    public List<SwiftKeywordToken> DeclarationModifierKeywords { get; internal set; } = [];
}