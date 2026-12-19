using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.AccessLevelModifiers.Modifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Variables.GetterSetterBlocks;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.AccessLevelModifiers.
    SetModifiers.Modifiers;

public class PrivateSetAccessLevelModifier :
    SwiftCompositeNode, IPrivateSetAccessLevelModifier
{
    private IReadOnlyPrivateAccessLevelModifier _accessLevelModifier;
    public IPrivateAccessLevelModifier AccessLevelModifier { get; }

    public OpeningParenthesis SetStart { get; }

    public Set Set { get; }

    public ClosingParenthesis SetEnd { get; }

    internal PrivateSetAccessLevelModifier(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        IPrivateAccessLevelModifier accessLevelModifier, OpeningParenthesis setStart, Set set, ClosingParenthesis setEnd)
        : base(buffer, children)
    {
        AccessLevelModifier = accessLevelModifier;
        SetStart = setStart;
        Set = set;
        SetEnd = setEnd;
    }

    IReadOnlyAccessLevelModifier IReadOnlySetAccessLevelModifier.AccessLevelModifier => AccessLevelModifier;

    IReadOnlyPrivateAccessLevelModifier IReadOnlyPrivateSetAccessLevelModifier.AccessLevelModifier => _accessLevelModifier;

    IAccessLevelModifier ISetAccessLevelModifier.AccessLevelModifier => AccessLevelModifier;
}
