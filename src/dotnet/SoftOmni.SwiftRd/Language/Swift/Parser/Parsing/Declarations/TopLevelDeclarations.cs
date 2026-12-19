using System;
using System.Collections.Generic;
using JetBrains.ReSharper.Psi.Parsing;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.ContextSensitive;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Markers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.DeclarationModifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.TopLevel;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.StatementGroups;
using SoftOmni.SwiftRd.Technology.Buffers;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing;

public partial class SwiftParser
{
    public static TopLevelDeclaration ParseTopLevelDeclaration(SwiftParser parser, SwiftLexer lexer, IEditableBuffer buffer,
        Settings.ISwiftParsingSettings parsingSettings)
    {
        List<ISwiftNode<SwiftCompositeNode>> children = [];
        List<IStatementGroup> statementGroups = [];
        List<IDeclaration> declarations = [];
        int bufferOffset = 0;

        List<ISwiftNode<SwiftCompositeNode>> currentStatementGroupChildren = [];
        List<IStatement> currentStatementGroupStatements = [];
        SubEditableBuffer currentStatementGroupBuffer = new(buffer, bufferOffset);

        bool previousWasStatement = false;
        bool needNewStatementGroup = false;

        while (true)
        {
            if (lexer.TokenType is null or MarkerToken)
            {
                return FinalizeTopLevelDeclaration();
            }

            if (lexer.TokenType.IsWhitespace)
            {
                bufferOffset = AdvanceAndAddCommentsWhitespace(buffer, bufferOffset, children, lexer);
                continue;
            }

            if (IsTopLevelDeclaration(lexer.TokenType))
            {
                if (previousWasStatement)
                {
                    IStatementGroup statementGroup = new StatementGroup(currentStatementGroupBuffer, currentStatementGroupChildren,
                        currentStatementGroupStatements);
                    statementGroups.Add(statementGroup);
                    children.Add(statementGroup);

                    needNewStatementGroup = true;
                }

                IDeclaration topLevelDeclaration = EatTopLevelDeclaration(parser, lexer, buffer, bufferOffset, parsingSettings);
                declarations.Add(topLevelDeclaration);
                children.Add(topLevelDeclaration);

                bufferOffset += topLevelDeclaration.GetTextLength();
                previousWasStatement = false;
                continue;
            }

            if (needNewStatementGroup)
            {
                currentStatementGroupBuffer = new SubEditableBuffer(buffer, bufferOffset);
                currentStatementGroupStatements = [];
                currentStatementGroupChildren = [];

                needNewStatementGroup = false;
            }

            IStatement topLevelStatement = EatTopLevelStatement(parser, lexer, buffer, bufferOffset, parsingSettings);
            currentStatementGroupStatements.Add(topLevelStatement);
            currentStatementGroupChildren.Add(topLevelStatement);

            bufferOffset += topLevelStatement.GetTextLength();
            previousWasStatement = true;
        }

        TopLevelDeclaration FinalizeTopLevelDeclaration()
        {
            if (currentStatementGroupChildren.Count <= 0)
            {
                return new TopLevelDeclaration(buffer, children, statementGroups, declarations);
            }

            StatementGroup statementGroup = new(currentStatementGroupBuffer, currentStatementGroupChildren, currentStatementGroupStatements);
            statementGroups.Add(statementGroup);
            children.Add(statementGroup);

            return new TopLevelDeclaration(buffer, children, statementGroups, declarations);
        }
    }

    private static IDeclaration EatTopLevelDeclaration(SwiftParser parser, SwiftLexer lexer, IEditableBuffer buffer, int bufferOffset,
        Settings.ISwiftParsingSettings parsingSettings)
    {
        parser._elementKindsStack.Push(ElementToBeCompletedKind.Declaration);

        List<ISwiftNode<SwiftCompositeNode>> children = [];
        List<ISwiftNode<SwiftCompositeNode>> declarationModifiers = [];

        int subBufferOffset = 0;
        SubEditableBuffer declarationBuffer = new(buffer, bufferOffset);
        while (true)
        {
            if (lexer.TokenType is null or StartOfFileToken or EndOfFileToken)
            {
                
            }
            else if (IsTopLevelDeclarationModifier(lexer.TokenType))
            {
                SubEditableBuffer declarationModifierBuffer = new(declarationBuffer, subBufferOffset);
                ISwiftNode<SwiftCompositeNode> declarationModifier = EatDeclarationModifier(lexer, declarationModifierBuffer, parsingSettings);
                declarationModifiers.Add(declarationModifier);
                children.Add(declarationModifier);
                continue;
            }
            else if (lexer.TokenType.IsComment)
            {
                AdvanceAndAddCommentsWhitespace(declarationBuffer, subBufferOffset, children, lexer);
                continue;
            }

            switch (lexer.TokenType)
            {
                case OpeningParenthesisToken or OpeningSquareBracketToken or OpeningCurlyBraceToken:
                    break;
                case OpeningAngleBracketToken:
                    break;
                case ClosingParenthesisToken or ClosingSquareBracketToken or ClosingCurlyBraceToken:
                    break;
                case ClosingAngleBracketToken:
                    break;
                case ClassKeywordToken or ProtocolLowercaseKeywordToken or StructKeywordToken or ActorKeywordToken:
                    break;
                case EnumKeywordToken:
                    break;
                case ExtensionKeywordToken:
                    break;
                case ImportKeywordToken:
                    break;
                case InitKeywordToken or DeinitKeywordToken:
                    break;
                case MacroKeywordToken:
                    break;
                case OperatorKeywordToken or PrefixKeywordToken or PostfixKeywordToken or InfixKeywordToken:
                    break;
                case PrecedenceGroupKeywordToken:
                    break;
            }
        }
    }

    private static ISwiftNode<SwiftCompositeNode> EatDeclarationModifier(SwiftLexer lexer, SubEditableBuffer declarationModifierBuffer,
        Settings.ISwiftParsingSettings settings)
    {
        lexer.Advance();
        switch (lexer.PreviousTokenType)
        {
            case ConvenienceKeywordToken:
                return new Convenience(declarationModifierBuffer);
            case DynamicKeywordToken:
                return new Dynamic(declarationModifierBuffer);
            case FinalKeywordToken:
                return new Final(declarationModifierBuffer);
            case InfixKeywordToken:
                return new Infix(declarationModifierBuffer);
            case LazyKeywordToken:
                return new Lazy(declarationModifierBuffer);
            case OptionalKeywordToken:
                return new Optional(declarationModifierBuffer);
            case OverrideKeywordToken:
                return new Override(declarationModifierBuffer);
            case PostfixKeywordToken:
                return new Postfix(declarationModifierBuffer);
            case PrefixKeywordToken:
                return new Prefix(declarationModifierBuffer);
            case RequiredKeywordToken:
                return new Required(declarationModifierBuffer);
            case StaticKeywordToken:
                return new Static(declarationModifierBuffer);
            case WeakKeywordToken:
                return new Weak(declarationModifierBuffer);
        }
        
        
    }

    private static IDeclaration EatTopLevelStatement(SwiftParser parser, SwiftLexer lexer, IEditableBuffer buffer, int bufferOffset,
        Settings.ISwiftParsingSettings parsingSettings)
    {
        throw new NotImplementedException();
    }

    private static bool IsTopLevelDeclaration(TokenNodeType token)
    {
        return token is AtToken or IDeclarationUsableKeywordToken and not VarKeywordToken and not LetKeywordToken;
    }

    private static bool IsTopLevelDeclarationModifier(TokenNodeType? token)
    {
        return token is ConvenienceKeywordToken or DynamicKeywordToken or FinalKeywordToken or InfixKeywordToken or LazyKeywordToken
            or OptionalKeywordToken or OverrideKeywordToken or PostfixKeywordToken or PrefixKeywordToken or RequiredKeywordToken or StaticKeywordToken
            or UnownedKeywordToken or SafeKeywordToken or UnsafeKeywordToken or WeakKeywordToken or PrivateKeywordToken or FilePrivateKeywordToken
            or InternalKeywordToken or PackageKeywordToken or PublicKeywordToken or OptionalKeywordToken or SetKeywordToken or MutatingKeywordToken
            or NonMutatingKeywordToken;
    }
}
