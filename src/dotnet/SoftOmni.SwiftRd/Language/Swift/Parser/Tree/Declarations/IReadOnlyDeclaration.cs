using JetBrains.Application.UI.Icons.CompiledIcons;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Enumerations.Members.RawValueStyle;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Enumerations.Members.UnionStyle;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations;

public interface IReadOnlyDeclaration : IReadOnlyStatement,
    IReadOnlyUnionStyleMember, IReadOnlyRawValueStyleMember
{

    public AnyCompiledIconClass Icon { get; }
}
