using System;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Literals;

public class StringLiteralContentToken : SwiftLiteral
{
    internal StringLiteralContentToken() : this(SwiftTokens.StringLiteralContentId, SwiftTokens.StringLiteralContentIndex)
    { }
    
    protected StringLiteralContentToken(string tokenId, int index)
        : base(tokenId, index)
    { }

    public override bool IsStringLiteral => true;

    public override string TokenRepresentation => SwiftTokens.StringLiteralContentId;

    public override LeafElementBase Create(IBuffer buffer, TreeOffset startOffset, TreeOffset endOffset)
    {
        throw new NotImplementedException();
    }
}

public class BackingStringLiteralContent : TokenLiteralBacker<string>
{
    public BackingStringLiteralContent(string valueOfContents, string value)
        : this(valueOfContents, value, SwiftTokens.StringLiteralContentIndex)
    { }

    protected BackingStringLiteralContent(string valueOfContents, string value, int index)
        : base(valueOfContents, value, index)
    { }
}
