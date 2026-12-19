using System;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Literals;

public class RegexLiteral : SwiftLiteral
{
    internal RegexLiteral()
        : base(SwiftTokens.RegularExpressionLiteralId, SwiftTokens.RegularExpressionLiteralIndex)
    { }

    public override string TokenRepresentation { get; } = SwiftTokens.RegularExpressionLiteralId;
    
    public override bool IsConstantLiteral => true;

    public override LeafElementBase Create(IBuffer buffer, TreeOffset startOffset, TreeOffset endOffset)
    {
        throw new NotImplementedException();
    }
}

public class RegexBackingLiteralToken : TokenLiteralBacker<RegularExpression>
{
    internal RegexBackingLiteralToken(RegularExpression valueOfContents, string value)
        : base(valueOfContents, value, SwiftTokens.FalseIndex)
    { }

    public const string Keyword = "false";
}
