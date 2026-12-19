using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Base;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;

public abstract class PunctuatorToken : SwiftTokenNodeType
{
    protected PunctuatorToken(string punctuator, string tokenId, int index)
        : base(tokenId, index)
    {
        TokenRepresentation = punctuator;
    }

    public override string TokenRepresentation { get; }
}

public abstract class PunctuatorToken<TAstLeafNode> : PunctuatorToken
    where TAstLeafNode : LeafElementBase, ISwiftPunctuator, new()
{
    protected PunctuatorToken(string punctuator, string tokenId, int index)
        : base(punctuator, tokenId, index)
    { }

    public override LeafElementBase Create(IBuffer buffer, TreeOffset startOffset, TreeOffset endOffset)
    {
        CheckAgainstValue(TokenRepresentation, buffer, Name);
        return new TAstLeafNode();
    }
}
