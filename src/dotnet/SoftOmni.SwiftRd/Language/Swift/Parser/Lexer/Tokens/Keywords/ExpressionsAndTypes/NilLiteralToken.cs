using System;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Semantics.Type.BuiltinTypes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Literals;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.ExpressionsAndTypes;

public class NilLiteralToken : SwiftLiteral
{
    internal NilLiteralToken()
        : base(SwiftTokens.NilId, SwiftTokens.NilIndex)
    { }

    public override LeafElementBase Create(IBuffer buffer, TreeOffset startOffset, TreeOffset endOffset)
    {
        throw new NotImplementedException();
    }

    public override bool IsConstantLiteral => true;

    public override bool ExpressionAndTypeUsable => true;

    public override string TokenRepresentation => SwiftTokens.NilId;
}

public class NilBackingLiteralToken : TokenLiteralBacker<object?>
{
    internal NilBackingLiteralToken()
        : base(null, Keyword, SwiftTokens.FalseIndex)
    { }

    public const string Keyword = "nil";
}
