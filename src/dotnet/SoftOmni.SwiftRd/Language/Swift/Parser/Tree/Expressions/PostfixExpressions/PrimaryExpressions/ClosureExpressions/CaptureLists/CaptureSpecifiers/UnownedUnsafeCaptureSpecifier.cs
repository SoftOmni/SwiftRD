using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.DeclarationModifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.DeclarationModifiers.Composite;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.
    ClosureExpressions.CaptureLists.CaptureSpecifiers;

public class UnownedUnsafeCaptureSpecifier : SwiftCompositeNode, IUnownedUnsafeCaptureSpecifier
{
    public Unowned Unowned { get; }

    public OpeningParenthesis UnsafeModifierStart { get; }

    public Unsafe UnsafeModifier { get; }

    public ClosingParenthesis UnsafeModifierEnd { get; }

    internal UnownedUnsafeCaptureSpecifier(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        Unowned unowned, OpeningParenthesis unsafeModifierStart, Unsafe unsafeModifier, ClosingParenthesis unsafeModifierEnd)
        : base(buffer, children)
    {
        Unowned = unowned;
        UnsafeModifierStart = unsafeModifierStart;
        UnsafeModifier = unsafeModifier;
        UnsafeModifierEnd = unsafeModifierEnd;
    }
}