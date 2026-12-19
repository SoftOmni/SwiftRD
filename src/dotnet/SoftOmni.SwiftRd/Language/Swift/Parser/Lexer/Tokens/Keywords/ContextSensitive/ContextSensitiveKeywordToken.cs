using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Keywords;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.ContextSensitive;

public interface IContextSensitiveKeywordToken;

public abstract class ContextSensitiveKeywordToken<TAstLeafNode>(string value, string tokenId, int index) :
    SwiftKeywordToken<TAstLeafNode>(value, tokenId, index), IContextSensitiveKeywordToken
    where TAstLeafNode : LeafElementBase, ISwiftKeywordNode<TAstLeafNode>, new()
{
    public override bool ContentSensitive => true;
}
