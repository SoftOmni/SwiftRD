using System;
using ExtendedNumerics;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Literals;

public class FloatingPointLiteralToken()
    : SwiftLiteral(SwiftTokens.FloatingPointLiteralId, SwiftTokens.FloatingPointLiteralIndex)
{
    public override bool IsConstantLiteral => true;

    public override string TokenRepresentation { get; } = SwiftTokens.FloatingPointLiteralId;

    public override LeafElementBase Create(IBuffer buffer, TreeOffset startOffset, TreeOffset endOffset)
    {
        throw new NotImplementedException();
    }
}

public class FloatingPointLiteralTokenBaker(
    BigDecimal valueOfContents,
    string value,
    FloatingPointRepresentation representation = FloatingPointRepresentation.Decimal) :
    TokenLiteralBacker<BigDecimal>(valueOfContents, value, SwiftTokens.FloatingPointLiteralIndex)
{
    public FloatingPointRepresentation Representation { get; internal set; } = representation;
}

public enum FloatingPointRepresentation
{
    Decimal,
    Hexadecimal
}
