using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.DeclarationModifiers.Composite;

public class UnownedUnsafeDeclarationModifier : SwiftCompositeNode, IUnownedUnsafeDeclarationModifier
{
    public Unowned Keyword { get; }

    public OpeningParenthesis SafeStart { get; }

    public Unsafe UnsafeKeyword { get; }

    public ClosingParenthesis SafeEnd { get; }

    internal UnownedUnsafeDeclarationModifier(IEditableBuffer buffer,
        IEnumerable<ISwiftNode<SwiftCompositeNode>> children, Unowned keyword, OpeningParenthesis safeStart,
        Unsafe unsafeKeyword, ClosingParenthesis safeEnd)
        : base(buffer, children)
    {
        Keyword = keyword;
        SafeStart = safeStart;
        UnsafeKeyword = unsafeKeyword;
        SafeEnd = safeEnd;
    }
}