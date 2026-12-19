using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.DeclarationModifiers.Composite;

public interface IReadOnlyUnownedUnsafeDeclarationModifier :
    IReadOnlyUnownedDeclarationModifier
{
    OpeningParenthesis SafeStart { get; }
    
    Unsafe UnsafeKeyword { get; }
    
    ClosingParenthesis SafeEnd { get; }
}