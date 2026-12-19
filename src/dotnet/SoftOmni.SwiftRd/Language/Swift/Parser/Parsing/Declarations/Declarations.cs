using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.ContextSensitive;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing;

public partial class SwiftParser
{
    private static class DeclarationParser
    {
        public static void ParseDeclaration(SwiftParser parser, SwiftLexer lexer, IEditableBuffer buffer,
            int currentOffset,
            ISwiftParsingSettings parsingSettings)
        {
            if (parser._elementKindsStack.Peek() is ElementToBeCompletedKind.Declaration)
            {
                parser._elementKindsStack.Pop();
            }

            // TODO: Log me
            parser._elementKindsStack.Push(ElementToBeCompletedKind.Declaration);
            switch (lexer.TokenType)
            {
                case AtToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.Attribute);
                    return;
                case ImportKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.ImportDeclaration);
                    break;
                case TypealiasKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.TypeAliasDeclaration);
                    break;
                case LetKeywordToken:
                case VarKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.PropertyDeclaration);
                    break;
                case FuncKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.FunctionDeclaration);
                    break;
                case EnumKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.EnumerationDeclaration);
                    break;
                case ClassKeywordToken:
                case StructKeywordToken:
                case ProtocolLowercaseKeywordToken:
                case ExtensionKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.MemberContainingDeclarationDeclaration);
                    break;
                case InitKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.InitializerDeclaration);
                    break;
                case DeinitKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.DeInitializerDeclaration);
                    break;
                case SubscriptKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.SubscriptDeclaration);
                    break;
                case MacroKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.MacroDeclaration);
                    break;
                case PrefixKeywordToken:
                case InfixKeywordToken:
                case PostfixKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.OperatorDeclaration);
                    break;
                case PrecedenceGroupKeywordToken:
                    parser._elementKindsStack.Push(ElementToBeCompletedKind.PrecedenceGroupDeclaration);
                    break;
            }
        }
    }
}
