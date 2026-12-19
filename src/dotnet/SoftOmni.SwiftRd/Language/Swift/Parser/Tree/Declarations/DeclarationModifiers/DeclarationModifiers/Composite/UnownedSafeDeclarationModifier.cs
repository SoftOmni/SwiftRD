using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.DeclarationModifiers.Composite;

public class UnownedSafeDeclarationModifier : SwiftCompositeNode, IUnownedSafeDeclarationModifier
{
    public Unowned Keyword { get; }

    public OpeningParenthesis SafeStart { get; }

    public Safe SafeKeyword { get; }

    public ClosingParenthesis SafeEnd { get; }

    internal UnownedSafeDeclarationModifier(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        Unowned keyword, OpeningParenthesis safeStart, Safe safeKeyword, ClosingParenthesis safeEnd)
        : base(buffer, children)
    {
        Keyword = keyword;
        SafeStart = safeStart;
        SafeKeyword = safeKeyword;
        SafeEnd = safeEnd;
    }
}
