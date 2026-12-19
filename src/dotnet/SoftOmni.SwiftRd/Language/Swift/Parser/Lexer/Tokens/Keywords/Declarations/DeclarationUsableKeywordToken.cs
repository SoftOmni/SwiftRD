using JetBrains.ReSharper.Psi.ExtensionsAPI.Tree;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Keywords;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Declarations;

public interface IDeclarationUsableKeywordToken;

public abstract class DeclarationUsableKeywordToken<AstLeafNode>(string value, string tokenId, int index) :
    SwiftKeywordToken<AstLeafNode>(value, tokenId, index), IDeclarationUsableKeywordToken
    where AstLeafNode : LeafElementBase, ISwiftKeywordNode<AstLeafNode>, new();