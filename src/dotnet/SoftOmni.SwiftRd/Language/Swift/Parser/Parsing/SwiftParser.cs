using System;
using System.Collections.Generic;
using JetBrains.ReSharper.Psi.Parsing;
using JetBrains.ReSharper.Psi.Tree;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Errors;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes;
using SoftOmni.SwiftRd.Language.Swift.ProjectModels;
using SoftOmni.SwiftRd.Language.Swift.ProjectModels.Modules;
using SoftOmni.SwiftRd.Language.Swift.Semantics.PrimitiveLiterals;
using SoftOmni.SwiftRd.Technology.Buffers;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing;

public partial class SwiftParser : IParser
{
    public SwiftFilteringLexer FilteringLexer { get; internal set; }
    
    public SwiftLexer CoreLexer { get; }

    public IPrimitiveLiteralTypeResolutionContext? PrimitiveLiteralTypeResolutionContext { get; internal set; } = null;
    
    public DocumentEditableBuffer Buffer { get; }

    private Stack<ElementToBeCompletedKind> _elementKindsStack = [];

    private Stack<IElementToBeCompleted> _incompleteDeclarationElements = [];
    
    public Settings.ISwiftParsingSettings ParsingSettings { get; }
    
    public Stack<AttributeGroup> Attributes { get; }

    public SwiftParser(SwiftFilteringLexer filteringLexer, SwiftPsiModule swiftPsiModule,
        SwiftPsiSourceFile sourceFile)
    {
        FilteringLexer = filteringLexer;
        CoreLexer = filteringLexer.CoreLexer;

        Buffer = new DocumentEditableBuffer(sourceFile.Document);
        ParsingSettings = GenerateDefaultSettings();
    }
    
    public IFile ParseFile()
    {
        return ParseTopLevelDeclaration(this, CoreLexer, Buffer, ParsingSettings);
    }

    private static BadElement ParseInvalidElement(SwiftLexer lexer, SubEditableBuffer buffer)
    {
        lexer.Advance();
        int increasedLength = 0;
        while (lexer.TokenType is InvalidToken)
        {
            increasedLength += 1;
        }
        
        buffer.IncreaseLengthBy(increasedLength);
        return new BadElement(buffer);
    }

    private static Settings.ISwiftParsingSettings GenerateDefaultSettings()
    {
        throw new System.NotImplementedException();
    }

    private bool DispatchToSpecificParserLogic()
    {
        if (_elementKindsStack.Count == 0)
        {
            return true;
        }
        
        ElementToBeCompletedKind nextElementToBeCompleted = _elementKindsStack.Pop();
        switch (nextElementToBeCompleted)
        {
            case ElementToBeCompletedKind.Declaration:
                DispatchToSpecificDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.MainTopLevelDeclaration:
                break;
            case ElementToBeCompletedKind.TopLevelDeclaration:
                break;
            case ElementToBeCompletedKind.ImportDeclaration:
                DispatchToSpecificImportDeclarationParsingLogic(attributeGroup:, attributeGroupAndElementBuffer: Buffer);
                break;
            case ElementToBeCompletedKind.PropertyDeclaration:
                DispatchToSpecificPropertyDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.TypeAliasDeclaration:
                DispatchToSpecificTypealiasDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.FunctionDeclaration:
                DispatchToSpecificFunctionDelcarationParsingLogic();
                break;
            case ElementToBeCompletedKind.MemberContainingDeclarationDeclaration:
                DispatchToSpecificDeclarationWithMembersDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.EnumerationDeclaration:
                DispatchToSpecificEnumerationDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.InitializerDeclaration:
                DispatchToSpecificInitializerDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.DeInitializerDeclaration:
                DispatchToSpecificDeinitializerDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.SubscriptDeclaration:
                DispatchToSpecificSubscriptDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.MacroDeclaration:
                DispatchToSpecificMacroDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.OperatorDeclaration:
                DispatchToSpecificOperatorDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.PrecedenceGroupDeclaration:
                DispatchToSpecificPrecedenceGroupDeclarationParsingLogic();
                break;
            case ElementToBeCompletedKind.StandardStatement:
                DispatchToSpecificStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.ForInStatement:
                DispatchToSpecificForInStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.CStyleForLoopStatement:
                DispatchToSpecificCStyleForLoopStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.WhileStatement:
                DispatchToSpecificWhileStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.RepeatWhileStatement:
                DispatchToSpecificRepeatWhileStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.IfStatement:
                DispatchToSpecificIfStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.GuardStatement:
                DispatchToSpecificGuardStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.SwitchStatement:
                DispatchToSpecificSwitchStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.LabeledStatement:
                DispatchToSpecificLabeledStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.BreakStatement:
                DispatchToSpecificBreakStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.ContinueStatement:
                DispatchToSpecificContinueStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.FallthroughStatement:
                DispatchToSpecificFallthroughStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.ReturnStatement:
                DispatchToSpecificReturnStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.ThrowStatement:
                DispatchToSpecificThrowStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.DeferStatement:
                DispatchToSpecificDeferStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.DoStatement:
                DispatchToSpecificDoStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.ConditionalCompilationBlock:
                DispatchToSpecificConditionalCompilationBlockParsingLogic();
                break;
            case ElementToBeCompletedKind.LineControlStatement:
                DispatchToSpecificLineControlStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.AvailabilityCondition:
                DispatchToSpecificAvailabilityConditionStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.CompilerDiagnosticStatement:
                DispatchToSpecificCompilerDiagnosticsStatementParsingLogic();
                break;
            case ElementToBeCompletedKind.Expression:
                break;
            case ElementToBeCompletedKind.PrefixExpression:
                break;
            case ElementToBeCompletedKind.PostfixExpression:
                break;
            case ElementToBeCompletedKind.PrimaryExpression:
                break;
            case ElementToBeCompletedKind.TryExpression:
                break;
            case ElementToBeCompletedKind.InOutExpression:
                break;
            case ElementToBeCompletedKind.AwaitExpression:
                break;
            case ElementToBeCompletedKind.ConditionalOperatorExpression:
                break;
            case ElementToBeCompletedKind.TypeCastingOperatorExpression:
                break;
            case ElementToBeCompletedKind.IdentifierGenericExpression:
                break;
            case ElementToBeCompletedKind.SelfExpression:
                break;
            case ElementToBeCompletedKind.SuperExpression:
                break;
            case ElementToBeCompletedKind.ConditionalExpression:
                break;
            case ElementToBeCompletedKind.ClosureExpression:
                break;
            case ElementToBeCompletedKind.ImplicitMemberExpression:
                break;
            case ElementToBeCompletedKind.ParenthesizedExpression:
                break;
            case ElementToBeCompletedKind.TupleExpression:
                break;
            case ElementToBeCompletedKind.MacroExpansionExpression:
                break;
            case ElementToBeCompletedKind.KeyPathExpression:
                break;
            case ElementToBeCompletedKind.SelectorExpression:
                break;
            case ElementToBeCompletedKind.KeyPathStringExpression:
                break;
            case ElementToBeCompletedKind.FunctionCallExpression:
                break;
            case ElementToBeCompletedKind.InitializerExpression:
                break;
            case ElementToBeCompletedKind.ExplicitMemberExpression:
                break;
            case ElementToBeCompletedKind.SubscriptExpression:
                break;
            case ElementToBeCompletedKind.ForcedValueExpression:
                break;
            case ElementToBeCompletedKind.OptionalChainingExpression:
                break;
            case ElementToBeCompletedKind.Type:
                break;
            case ElementToBeCompletedKind.TypeIdentifier:
                break;
            case ElementToBeCompletedKind.TupleType:
                break;
            case ElementToBeCompletedKind.FunctionType:
                break;
            case ElementToBeCompletedKind.ArrayOrDictionaryType:
                break;
            case ElementToBeCompletedKind.OptionalType:
                break;
            case ElementToBeCompletedKind.ImplicitlyUnwrappedType:
                break;
            case ElementToBeCompletedKind.ProtocolCompositionType:
                break;
            case ElementToBeCompletedKind.OpaqueType:
                break;
            case ElementToBeCompletedKind.BoxedProtocolType:
                break;
            case ElementToBeCompletedKind.MetatypeType:
                break;
            case ElementToBeCompletedKind.TypeInheritanceClause:
                break;
            case ElementToBeCompletedKind.Pattern:
                break;
            case ElementToBeCompletedKind.ValueBindingPattern:
                break;
            case ElementToBeCompletedKind.TuplePattern:
                break;
            case ElementToBeCompletedKind.EnumerationCasePattern:
                break;
            case ElementToBeCompletedKind.OptionalPattern:
                break;
            case ElementToBeCompletedKind.TypeCastingPattern:
                break;
            case ElementToBeCompletedKind.ExpressionPattern:
                break;
            case ElementToBeCompletedKind.Attribute:
                break;
            case ElementToBeCompletedKind.GenericParameterClause:
                break;
            case ElementToBeCompletedKind.GenericWhereClause:
                break;
            case ElementToBeCompletedKind.GenericArgumentClause:
                break;
            case ElementToBeCompletedKind.Literal:
                break;
            case ElementToBeCompletedKind.StringLiteral:
                break;
            case ElementToBeCompletedKind.MultilineStringLiteral:
                break;
            case ElementToBeCompletedKind.InterpolatedValue:
                break;
            case ElementToBeCompletedKind.DispatchOrder:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        
    }
}
