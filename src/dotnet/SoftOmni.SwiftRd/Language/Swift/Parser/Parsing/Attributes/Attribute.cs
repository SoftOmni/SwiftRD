using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using JetBrains.ReSharper.Psi.Parsing;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Base;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.ContextSensitive;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Errors;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.ExpressionsAndTypes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Identifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Keywords;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Literals;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Markers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Patterns;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Reserved;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Statements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes.BalancedBracketBalancedTokens;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.LeafNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Actors;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Constants;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.AccessLevelModifiers.Keywords;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.ActorIsolationModifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.DeclarationModifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.DeclarationModifiers.Composite;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeInitializers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Enumerations.Cases;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Extensions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Functions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Functions.ParameterClauses.ParameterModifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Imports;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Initializers.Inits;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Macros;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Operators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.PrecedenceGroups;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Protocols;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Protocols.Members;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Structs;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Subscripts;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.TypeAliases;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Variables;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.InfixExpressions.TypeCastingOperators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.ClosureExpressions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.ISelfExpressions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.ISuperClassExpressions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.KeyPathStringExpressions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.Literals.ComposedLiterals.PlaygroundLiterals.
    Colors;
using
    SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.Literals.ComposedLiterals.PlaygroundLiterals.Files;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.Literals.ComposedLiterals.PlaygroundLiterals.
    Images;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.Literals.Literals;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.Literals.Literals.FloatingPointLiterals;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.Literals.Literals.IntegerLiterals;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.Literals.Literals.NilLiterals;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.SelectorExpressions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.TryOperators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Generics.GenericWhereClauseClauses;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Identifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Patterns.Destructuring.Wildcards;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.PreviouslyReservedElements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.BranchStatements.Guard;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.BranchStatements.Ifs;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.BranchStatements.Switches;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.BranchStatements.Switches.SwitchCases.DefaultSwitchCases;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.CompilerControlStatements.AvailabilityConditions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.CompilerControlStatements.CompileTimeDiagnostics;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.CompilerControlStatements.ConditionalCompilationBlock.Directives;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.CompilerControlStatements.LineControlStatements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.ControlTransferStatements.BreakStatements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.ControlTransferStatements.ContinueStatements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.ControlTransferStatements.FallthroughStatements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.ControlTransferStatements.ReturnStatements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.ControlTransferStatements.ThrowStatements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.DeferStatements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.DoStatements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.DoStatements.CatchClauses;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.LoopStatements.ForInStatements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.LoopStatements.RepeatWhileStatements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.LoopStatements.WhileLoops;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.AnyTypes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.BoxedProtocolTypes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.FunctionTypes.ThrowClauses;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.SelfTypes;
using SoftOmni.SwiftRd.Technology;
using Attribute = SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes.Attribute;
using Class = SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Classes.Class;
using ParenthesisBlock =
    (SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators.OpeningParenthesis start,
    System.Collections.Generic.List<SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root.ISwiftNode<
        SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes.SwiftCompositeNode>> children,
    System.Collections.Generic.List<SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes.IBalancedToken> balancedTokens);
using SquareBracketBlock =
    (SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators.OpeningSquareBracket start,
    System.Collections.Generic.List<SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root.ISwiftNode<
        SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes.SwiftCompositeNode>> children,
    System.Collections.Generic.List<SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes.IBalancedToken> balancedTokens);
using CurlyBraceBlock =
    (SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators.OpeningCurlyBrace start,
    System.Collections.Generic.List<SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root.ISwiftNode<
        SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes.SwiftCompositeNode>> children,
    System.Collections.Generic.List<SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes.IBalancedToken> balancedTokens);
using Enum = SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Enumerations.Enum;
using Internal = SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.DeclarationModifiers.AccessLevelModifiers.Keywords.Internal;
using SubEditableBuffer = SoftOmni.SwiftRd.Technology.Buffers.SubEditableBuffer;


namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing;

public partial class SwiftParser
{
    private static partial class AttributeParser
    {
        public static IAttribute? ParseAttribute(SwiftLexer lexer, Settings.ISwiftParsingSettings settings, IEditableBuffer buffer, int currentOffset,
            List<ISwiftNode<SwiftCompositeNode>> children)
        {
            if (lexer.TokenType is not AtToken)
            {
                return null;
            }

            SubEditableBuffer attributeBuffer = new(buffer, currentOffset, lexer.TokenLength);

            int subOffset = 0;
            SubEditableBuffer attributeIntroducerBuffer = new(attributeBuffer, subOffset, lexer.TokenLength);
            At at = new(attributeIntroducerBuffer);

            children.Add(at);

            subOffset += lexer.TokenLength;
            lexer.Advance();
            List<ISwiftNode<SwiftCompositeNode>> potentialWhitespaceNodes = [];

            SubEditableBuffer identifierBuffer;
            if (lexer.TokenType is IdentifierToken)
            {
                attributeBuffer.IncreaseLengthBy(lexer.TokenLength);
                identifierBuffer = new SubEditableBuffer(attributeBuffer, subOffset, lexer.TokenLength);
            }
            else
            {
                identifierBuffer = new SubEditableBuffer(attributeBuffer, subOffset);
            }

            IIdentifier identifier = new Identifier(identifierBuffer);
            children.Add(identifier);

            OpeningParenthesis? attributeStart = null;
            ISwiftPunctuator? incorrectAttributeStart = null;

            ClosingParenthesis? attributeEnd;
            ISwiftPunctuator? incorrectAttributeEnd;

            if (IsInappropriateClosingBraceToleratedForAttributeParsing(lexer, settings))
            {
                SubEditableBuffer emptyIdentifierBuffer = new(attributeBuffer, subOffset);
                Identifier emptyIdentifier = new(emptyIdentifierBuffer);
                children.Add(emptyIdentifier);

                TokenNodeType previousToken = lexer.TokenType;
                int previousTokenLength = lexer.TokenLength;
                lexer.Advance();

                if (!IsAcceptedOpeningBraceForAttributeParsingGivenInappropriatePrior(lexer, settings))
                {
                    if (!ShouldIncludeClosingBraceInAttributeIfNoAcceptableFollowup(previousToken, settings))
                    {
                        return new Attribute(attributeBuffer, children, at, emptyIdentifier, null, [], null);
                    }

                    attributeBuffer.IncreaseLengthBy(previousTokenLength);
                    IEditableBuffer closingBraceBuffer =
                        new SubEditableBuffer(attributeBuffer, attributeIntroducerBuffer.Length, previousTokenLength);

                    switch (previousToken)
                    {
                        case ClosingParenthesisToken:
                            ClosingParenthesis closingParenthesis = new(closingBraceBuffer);
                            return new Attribute(attributeBuffer, children, at, emptyIdentifier, null, [], closingParenthesis);
                        case ClosingSquareBracketToken:
                            ClosingSquareBracket closingSquareBracket = new(closingBraceBuffer);
                            return new Attribute(attributeBuffer, children, at, emptyIdentifier, null, [], closingSquareBracket);
                        case ClosingCurlyBraceToken:
                            ClosingCurlyBrace closingCurlyBrace = new(closingBraceBuffer);
                            return new Attribute(attributeBuffer, children, at, emptyIdentifier, null, [], closingCurlyBrace);
                        default:
                            // TODO: log this as an error
                            return new Attribute(attributeBuffer, children, at, emptyIdentifier, null, [], null);
                    }
                }

                SubEditableBuffer inappropriatePriorTokenBuffer = new(attributeBuffer, subOffset, previousTokenLength);
                SwiftLeafNode<SwiftCompositeNode>? inappropriatePriorElement =
                    BuildPriorInappropriateElement(previousToken, inappropriatePriorTokenBuffer);
                if (inappropriatePriorElement is null)
                {
                    // TODO: log this
                    return new Attribute(attributeBuffer, children, at, identifier, null, [], null);
                }

                children.Add(inappropriatePriorElement);
                subOffset += lexer.TokenLength;
            }
            else if (!IsAcceptedOpeningBraceForAttributeParsing(lexer, settings))
            {
                return new Attribute(attributeBuffer, children, at, identifier, null, [], null);
            }

            SubEditableBuffer attributeStartBuffer = new(attributeBuffer, subOffset, lexer.TokenLength);
            if (lexer.TokenType is OpeningParenthesisToken)
            {
                attributeStart = new OpeningParenthesis(attributeStartBuffer);
                children.Add(attributeStart);
            }
            else
            {
                incorrectAttributeStart = BuildInappropriateStartElement(lexer.TokenType, attributeStartBuffer);
                if (incorrectAttributeStart is null)
                {
                    return new Attribute(attributeBuffer, children, at, identifier, null, [], null);
                }

                children.Add(incorrectAttributeStart);
            }

            subOffset += lexer.TokenLength;

            OpeningSquareBracket? potentialLeftSquareBracketStart = incorrectAttributeStart as OpeningSquareBracket;
            OpeningCurlyBrace? potentialLeftCurlyBraceStart = incorrectAttributeStart as OpeningCurlyBrace;

            (List<IBalancedToken> balancedTokens, attributeEnd, incorrectAttributeEnd) = ParseAttributeCore(lexer, settings, attributeBuffer,
                subOffset, children, attributeStart, potentialLeftSquareBracketStart, potentialLeftCurlyBraceStart);
            if (attributeEnd is null && incorrectAttributeEnd is null)
            {
                if (attributeStart is null)
                {
                    return new Attribute(attributeBuffer, children, at, identifier, incorrectAttributeStart, balancedTokens, null);
                }

                return new Attribute(attributeBuffer, children, at, identifier, attributeStart, balancedTokens, null);
            }

            if (attributeEnd is null)
            {
                if (attributeStart is null)
                {
                    return new Attribute(attributeBuffer, children, at, identifier, incorrectAttributeStart, balancedTokens, incorrectAttributeEnd);
                }

                return new Attribute(attributeBuffer, children, at, identifier, attributeStart, balancedTokens, incorrectAttributeEnd);
            }

            if (attributeStart is null)
            {
                return new Attribute(attributeBuffer, children, at, identifier, incorrectAttributeStart, balancedTokens, attributeEnd);
            }

            return new Attribute(attributeBuffer, children, at, identifier, attributeStart, balancedTokens, attributeEnd);
        }

        private enum BlockKind
        {
            Parenthesis,
            SquareBracket,
            CurlyBrace
        }

        private static (List<IBalancedToken> balancedTokens, ClosingParenthesis? attributeEnd, ISwiftPunctuator? incorrentAtributeEnd)
            ParseAttributeCore(SwiftLexer lexer, Settings.ISwiftParsingSettings settings, IEditableBuffer buffer, int subOffset,
                List<ISwiftNode<SwiftCompositeNode>> children, OpeningParenthesis? parenthesisStart, OpeningSquareBracket? squareBracketStart = null,
                OpeningCurlyBrace? curlyBraceStart = null)
        {
            bool isNormalStart = lexer.TokenType is OpeningParenthesisToken;
            lexer.Advance();

            Stack<ParenthesisBlock> parenthesesBlocks = [];
            Stack<SquareBracketBlock> squareBracketBlocks = [];
            Stack<CurlyBraceBlock> curlyBraceBlocks = [];

            Stack<BlockKind> blockKindsStack = [];
            Stack<SubEditableBuffer> subBuffers = [];

            List<IBalancedToken> currentBalancedTokens = [];
            List<ISwiftNode<SwiftCompositeNode>> currentBlockChildren;

            SubEditableBuffer currentBuffer = new(buffer, subOffset);
            if (isNormalStart)
            {
                parenthesesBlocks.Push((parenthesisStart!, [], []));
                currentBlockChildren = parenthesesBlocks.Peek().children;
                blockKindsStack.Push(BlockKind.Parenthesis);
            }
            else if (squareBracketStart is not null)
            {
                squareBracketBlocks.Push((squareBracketStart, [], []));
                currentBlockChildren = squareBracketBlocks.Peek().children;
                blockKindsStack.Push(BlockKind.SquareBracket);
            }
            else if (curlyBraceStart is not null)
            {
                curlyBraceBlocks.Push((curlyBraceStart, [], []));
                currentBlockChildren = curlyBraceBlocks.Peek().children;
                blockKindsStack.Push(BlockKind.CurlyBrace);
            }
            else
            {
                return (currentBalancedTokens, null, null);
            }

            while (true)
            {
                Func<TokenNodeType, bool> endOfWalkingCondition =
                    EndOfWalkingConditionGenerator(blockKindsStack.Peek(), blockKindsStack.Count <= 1, settings);
                EatChildren(lexer, currentBuffer, currentBalancedTokens, currentBlockChildren, endOfWalkingCondition);

                bool shouldStopDueToConstruct = lexer.TokenType is MarkerToken ||
                                                settings.GetAttributeParsingEndSettingsPolicy.StopIfDetectedOtherConstructEvenIfUnterminated &&
                                                ShouldStopBecauseOfEndingConstruct(lexer.TokenType!);
                bool shouldStopDueToFinalBracket = blockKindsStack.Count == 1 &&
                                                   lexer.TokenType is ClosingParenthesisToken or ClosingSquareBracketToken or ClosingCurlyBraceToken;
                if (lexer.TokenType is null || shouldStopDueToConstruct || shouldStopDueToFinalBracket)
                {
                    break;
                }

                if (lexer.TokenType is ClosingParenthesisToken or ClosingSquareBracketToken or ClosingCurlyBraceToken)
                {
                    currentBuffer = ProcessBracketBalancedTokenEnd(lexer, currentBuffer, blockKindsStack, parenthesesBlocks, squareBracketBlocks,
                        curlyBraceBlocks, subBuffers, ref currentBlockChildren, ref currentBalancedTokens, ref parenthesisStart,
                        ref squareBracketStart, ref curlyBraceStart);
                    continue;
                }


                currentBlockChildren = ProcessBracketBalancedTokenStart(lexer, subBuffers, parenthesesBlocks, blockKindsStack, squareBracketBlocks,
                    curlyBraceBlocks, out currentBalancedTokens, ref currentBuffer, ref parenthesisStart, ref squareBracketStart, ref curlyBraceStart);
            }


            IBalancedToken? blockBalancedTokenHolder = null;
            while (blockKindsStack.Count > 1)
            {
                if (subBuffers.Count == 0)
                {
                    break;
                }
                
                BlockKind blockToEnd = blockKindsStack.Pop();
                switch (blockToEnd)
                {
                    case BlockKind.Parenthesis:
                        ParenthesisBlock parenthesisBlock = parenthesesBlocks.Pop();
                        if (blockBalancedTokenHolder is not null)
                        {
                            parenthesisBlock.balancedTokens.Add(blockBalancedTokenHolder);
                            parenthesisBlock.children.Add(blockBalancedTokenHolder);
                        }
                        
                        blockBalancedTokenHolder = new ParenthesisBracketBalancedToken(subBuffers.Pop(), parenthesisBlock.children,
                            parenthesisBlock.start, parenthesisBlock.balancedTokens, null);
                        break;
                    case BlockKind.SquareBracket:
                        SquareBracketBlock squareBracketBlock = squareBracketBlocks.Pop();
                        if (blockBalancedTokenHolder is not null)
                        {
                            squareBracketBlock.balancedTokens.Add(blockBalancedTokenHolder);
                            squareBracketBlock.children.Add(blockBalancedTokenHolder);
                        }
                        
                        blockBalancedTokenHolder = new SquareBracketBracketBalancedToken(subBuffers.Pop(), squareBracketBlock.children,
                            squareBracketBlock.start, squareBracketBlock.balancedTokens, null);
                        break;
                    case BlockKind.CurlyBrace:
                        CurlyBraceBlock curlyBraceBlock = curlyBraceBlocks.Pop();
                        if (blockBalancedTokenHolder is not null)
                        {
                            curlyBraceBlock.balancedTokens.Add(blockBalancedTokenHolder);
                            curlyBraceBlock.children.Add(blockBalancedTokenHolder);
                        }
                        
                        blockBalancedTokenHolder = new CurlyBraceBracketBalancedToken(subBuffers.Pop(), curlyBraceBlock.children,
                            curlyBraceBlock.start, curlyBraceBlock.balancedTokens, null);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            if (blockKindsStack.Count != 1)
            {
                // TODO: Log that something is wrong with the parser's logic
            }

            if (lexer.TokenType is null or EndOfFileToken)
            {
                BlockKind mainBlockKind = blockKindsStack.Pop();
                switch (mainBlockKind)
                {
                    case BlockKind.Parenthesis:
                        ParenthesisBlock parenthesisBlock = parenthesesBlocks.Peek();
                        return (parenthesisBlock.balancedTokens, null, null);
                    case BlockKind.SquareBracket:
                        SquareBracketBlock squareBracketBlock = squareBracketBlocks.Peek();
                        return (squareBracketBlock.balancedTokens, null, null);
                    case BlockKind.CurlyBrace:
                        CurlyBraceBlock curlyBraceBlock = curlyBraceBlocks.Peek();
                        return (curlyBraceBlock.balancedTokens, null, null);
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            SubEditableBuffer rootBuffer = subBuffers.Pop();
            ClosingParenthesis? closingParenthesis = null;
            ISwiftPunctuator? incorrectClosingBrace = null;
            
            switch (lexer.TokenType)
            {
                case ClosingParenthesisToken:
                    closingParenthesis = new ClosingParenthesis(rootBuffer);
                    break;
                case ClosingSquareBracketToken:
                    incorrectClosingBrace = new ClosingSquareBracket(rootBuffer);
                    break;
                case ClosingCurlyBraceToken:
                    incorrectClosingBrace = new ClosingCurlyBrace(rootBuffer);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            List<IBalancedToken> balancedTokens = blockKindsStack.Pop() switch
            {
                BlockKind.Parenthesis => parenthesesBlocks.Pop().balancedTokens,
                BlockKind.SquareBracket => squareBracketBlocks.Pop().balancedTokens,
                BlockKind.CurlyBrace => curlyBraceBlocks.Pop().balancedTokens,
                _ => throw new ArgumentOutOfRangeException()
            };

            return (balancedTokens, closingParenthesis, incorrectClosingBrace);
        }

        private static List<ISwiftNode<SwiftCompositeNode>> ProcessBracketBalancedTokenStart(SwiftLexer lexer, Stack<SubEditableBuffer> subBuffers,
            Stack<ParenthesisBlock> parenthesesBlocks, Stack<BlockKind> blockKindsStack, Stack<SquareBracketBlock> squareBracketBlocks,
            Stack<CurlyBraceBlock> curlyBraceBlocks, out List<IBalancedToken> currentBalancedTokens, ref SubEditableBuffer currentBuffer,
            ref OpeningParenthesis? parenthesisStart, ref OpeningSquareBracket? squareBracketStart, ref OpeningCurlyBrace? curlyBraceStart)
        {
            List<ISwiftNode<SwiftCompositeNode>> currentBlockChildren = [];
            currentBalancedTokens = [];
            currentBuffer = new SubEditableBuffer(currentBuffer, currentBuffer.Length - lexer.TokenLength, lexer.TokenLength);

            subBuffers.Push(currentBuffer);
            SubEditableBuffer startBuffer = new(currentBuffer, 0, lexer.TokenLength);
            switch (lexer.TokenType)
            {
                case OpeningParenthesisToken:
                    parenthesisStart = new OpeningParenthesis(startBuffer);

                    parenthesesBlocks.Push((parenthesisStart, currentBlockChildren, currentBalancedTokens));
                    blockKindsStack.Push(BlockKind.Parenthesis);
                    break;
                case OpeningSquareBracketToken:
                    squareBracketStart = new OpeningSquareBracket(startBuffer);

                    squareBracketBlocks.Push((squareBracketStart, currentBlockChildren, currentBalancedTokens));
                    blockKindsStack.Push(BlockKind.SquareBracket);
                    break;
                case OpeningCurlyBraceToken:
                    curlyBraceStart = new OpeningCurlyBrace(startBuffer);

                    curlyBraceBlocks.Push((curlyBraceStart, currentBlockChildren, currentBalancedTokens));
                    blockKindsStack.Push(BlockKind.CurlyBrace);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return currentBlockChildren;
        }

        private static SubEditableBuffer ProcessBracketBalancedTokenEnd(SwiftLexer lexer, SubEditableBuffer currentBuffer,
            Stack<BlockKind> blockKindsStack, Stack<ParenthesisBlock> parenthesesBlocks, Stack<SquareBracketBlock> squareBracketBlocks,
            Stack<CurlyBraceBlock> curlyBraceBlocks, Stack<SubEditableBuffer> subBuffers,
            ref List<ISwiftNode<SwiftCompositeNode>> currentBlockChildren, ref List<IBalancedToken> balancedTokens,
            ref OpeningParenthesis? parenthesisStart, ref OpeningSquareBracket? squareBracketStart, ref OpeningCurlyBrace? curlyBraceStart)
        {
            int placementIndex = currentBuffer.Length;
            currentBuffer.IncreaseLengthBy(lexer.TokenLength, true);
            SubEditableBuffer newElementSubBuffer = new(currentBuffer, placementIndex, lexer.TokenLength);

            ClosingParenthesis? rightParenthesis = null;
            ClosingSquareBracket? rightSquareBracket = null;
            ClosingCurlyBrace? rightCurlyBrace = null;
            ISwiftPunctuator? rightClosingMisplacedBrace = null;

            switch (lexer.TokenType)
            {
                case ClosingParenthesisToken:
                    if (blockKindsStack.Peek() is BlockKind.Parenthesis)
                    {
                        rightParenthesis = new ClosingParenthesis(newElementSubBuffer);
                    }
                    else
                    {
                        rightClosingMisplacedBrace = new ClosingParenthesis(newElementSubBuffer);
                    }

                    break;
                case ClosingSquareBracketToken:
                    if (blockKindsStack.Peek() is BlockKind.SquareBracket)
                    {
                        rightSquareBracket = new ClosingSquareBracket(newElementSubBuffer);
                    }
                    else
                    {
                        rightClosingMisplacedBrace = new ClosingSquareBracket(newElementSubBuffer);
                    }

                    break;
                case ClosingCurlyBraceToken:
                    if (blockKindsStack.Peek() is BlockKind.CurlyBrace)
                    {
                        rightCurlyBrace = new ClosingCurlyBrace(newElementSubBuffer);
                    }
                    else
                    {
                        rightClosingMisplacedBrace = new ClosingCurlyBrace(newElementSubBuffer);
                    }

                    break;
            }

            IBalancedToken balancedToken;
            if (rightClosingMisplacedBrace is not null)
            {
                balancedToken = blockKindsStack.Peek() switch
                {
                    BlockKind.Parenthesis => new ParenthesisBracketBalancedToken(currentBuffer, currentBlockChildren, parenthesesBlocks.Pop().start,
                        balancedTokens, rightClosingMisplacedBrace),
                    BlockKind.SquareBracket => new SquareBracketBracketBalancedToken(currentBuffer, currentBlockChildren,
                        squareBracketBlocks.Pop().start, balancedTokens, rightClosingMisplacedBrace),
                    BlockKind.CurlyBrace => new CurlyBraceBracketBalancedToken(currentBuffer, currentBlockChildren, curlyBraceBlocks.Pop().start,
                        balancedTokens, rightClosingMisplacedBrace),
                    _ => throw new ArgumentOutOfRangeException()
                };
            }
            else
            {
                balancedToken = blockKindsStack.Peek() switch
                {
                    BlockKind.Parenthesis => new ParenthesisBracketBalancedToken(currentBuffer, currentBlockChildren, parenthesesBlocks.Pop().start,
                        balancedTokens, rightParenthesis),
                    BlockKind.SquareBracket => new SquareBracketBracketBalancedToken(currentBuffer, currentBlockChildren,
                        squareBracketBlocks.Pop().start, balancedTokens, rightSquareBracket),
                    BlockKind.CurlyBrace => new CurlyBraceBracketBalancedToken(currentBuffer, currentBlockChildren, curlyBraceBlocks.Pop().start,
                        balancedTokens, rightCurlyBrace),
                    _ => throw new ArgumentOutOfRangeException()
                };
            }

            subBuffers.Pop();
            currentBuffer = subBuffers.Peek();

            blockKindsStack.Pop();
            switch (blockKindsStack.Peek())
            {
                case BlockKind.Parenthesis:
                    ParenthesisBlock parenthesisBlockData = parenthesesBlocks.Peek();
                    currentBlockChildren = parenthesisBlockData.children;
                    balancedTokens = parenthesisBlockData.balancedTokens;
                    parenthesisStart = parenthesisBlockData.start;
                    break;
                case BlockKind.SquareBracket:
                    SquareBracketBlock squareBracketBlockData = squareBracketBlocks.Peek();
                    currentBlockChildren = squareBracketBlockData.children;
                    balancedTokens = squareBracketBlockData.balancedTokens;
                    squareBracketStart = squareBracketBlockData.start;
                    break;
                case BlockKind.CurlyBrace:
                    CurlyBraceBlock curlyBracketBlockData = curlyBraceBlocks.Peek();
                    currentBlockChildren = curlyBracketBlockData.children;
                    balancedTokens = curlyBracketBlockData.balancedTokens;
                    curlyBraceStart = curlyBracketBlockData.start;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            balancedTokens = blockKindsStack.Peek() switch
            {
                BlockKind.Parenthesis => parenthesesBlocks.Peek().balancedTokens,
                BlockKind.SquareBracket => squareBracketBlocks.Peek().balancedTokens,
                BlockKind.CurlyBrace => curlyBraceBlocks.Peek().balancedTokens,
                _ => throw new ArgumentOutOfRangeException()
            };

            balancedTokens.Add(balancedToken);
            return currentBuffer;
        }

        private static void EatChildren(SwiftLexer lexer, SubEditableBuffer parentBuffer, List<IBalancedToken> balancedTokens,
            List<ISwiftNode<SwiftCompositeNode>> currentBlockChildren, Func<TokenNodeType, bool> endOfWalkingConditionGenerator)
        {
            int offset = 0;
            List<ISwiftNode<SwiftCompositeNode>> whitespaceNodeHolder = [];
            while (lexer.TokenType is not null && endOfWalkingConditionGenerator(lexer.TokenType))
            {
                parentBuffer.IncreaseLengthBy(lexer.TokenLength);
                if (lexer.TokenType.IsWhitespace)
                {
                    offset = AdvanceAndAddCommentsWhitespace(parentBuffer, offset, whitespaceNodeHolder, lexer);
                }

                currentBlockChildren.AddRange(whitespaceNodeHolder);
                whitespaceNodeHolder.Clear();
                if (lexer.TokenType.IsStringLiteral)
                {
                    IBalancedToken stringLiteral = EatStringLiteral(parentBuffer, offset, lexer);
                    balancedTokens.Add(stringLiteral);
                    currentBlockChildren.Add(stringLiteral);
                    lexer.Advance();
                    continue;
                }

                IEditableBuffer buffer = new SubEditableBuffer(parentBuffer, offset, lexer.TokenLength);
                IBalancedToken standardBalancedToken = CreateStandardBalancedToken(buffer, lexer.TokenType, lexer);
                balancedTokens.Add(standardBalancedToken);
                currentBlockChildren.Add(standardBalancedToken);
                lexer.Advance();
            }

            currentBlockChildren.AddRange(whitespaceNodeHolder);
        }

        private static IBalancedToken CreateStandardBalancedToken(IEditableBuffer buffer, TokenNodeType tokenNodeType, SwiftLexer lexer)
        {
            SubEditableBuffer elementBuffer = new(buffer, 0);
            ISwiftNode<SwiftCompositeNode> element = tokenNodeType switch
            {
                IdentifierToken => new Identifier(elementBuffer),
                IntegerLiteralToken => new IntegerLiteral(elementBuffer, lexer.IntegerBackingLiteralToken.ValueOfContents,
                    lexer.IntegerBackingLiteralToken.Representation switch
                    {
                        IntegerRepresentation.Binary => IReadOnlyIntegerLiteral.Base.Binary,
                        IntegerRepresentation.Octal => IReadOnlyIntegerLiteral.Base.Octal,
                        IntegerRepresentation.Decimal => IReadOnlyIntegerLiteral.Base.Decimal,
                        IntegerRepresentation.Hexadecimal => IReadOnlyIntegerLiteral.Base.Hexadecimal,
                        _ => IReadOnlyIntegerLiteral.Base.Decimal
                    }),
                FloatingPointLiteralToken => new FloatingPointLiteral(elementBuffer, lexer.FloatingPointBackingLiteralToken.ValueOfContents),
                ErroneousFloatingPointLiteralToken => new FloatingPointLiteral(lexer.ErroneousFloatingPointBackingErrorCase, elementBuffer,
                    lexer.FloatingPointBackingLiteralToken.ValueOfContents),
                OpeningAngleBracketToken => new OpeningAngleBracket(elementBuffer),
                ClosingAngleBracketToken => new ClosingAngleBracket(elementBuffer),
                PeriodToken => new Period(elementBuffer),
                CommaToken => new Comma(elementBuffer),
                ColonToken => new Colon(elementBuffer),
                SemicolonToken => new Semicolon(elementBuffer),
                EqualsToken => new Equal(elementBuffer),
                AtToken => new At(elementBuffer),
                HashToken => new Hash(elementBuffer),
                AmpersandToken => new Ampersand(elementBuffer),
                ArrowToken => new Arrow(elementBuffer),
                BacktickToken => new Backtick(elementBuffer),
                QuestionMarkToken => new QuestionMark(elementBuffer),
                ExclamationMarkToken => new ExclamationMark(elementBuffer),
                AssociatedTypeKeywordToken => new AssociatedType(elementBuffer),
                ActorKeywordToken => new Actor(elementBuffer),
                BorrowingKeywordToken => new Borrowing(elementBuffer),
                ClassKeywordToken => new Class(elementBuffer),
                ConsumingKeywordToken => new Consuming(elementBuffer),
                DeinitKeywordToken => new DeInit(elementBuffer),
                EnumKeywordToken => new Enum(elementBuffer),
                ExtensionKeywordToken => new Extension(elementBuffer),
                FilePrivateKeywordToken => new FilePrivate(elementBuffer),
                FuncKeywordToken => new Func(elementBuffer),
                ImportKeywordToken => new Import(elementBuffer),
                InitKeywordToken => new Init(elementBuffer),
                InoutKeywordToken => new InOut(elementBuffer),
                InternalKeywordToken => new Internal(elementBuffer),
                LetKeywordToken => new Let(elementBuffer),
                NonIsolatedKeywordToken => new NonIsolated(elementBuffer),
                OpenKeywordToken => new Open(elementBuffer),
                OperatorKeywordToken => new OperatorKeyword(elementBuffer),
                PrecedenceGroupKeywordToken => new PrecedenceGroupKeyword(elementBuffer),
                PrivateKeywordToken => new Private(elementBuffer),
                ProtocolLowercaseKeywordToken => new Protocol(elementBuffer),
                PublicKeywordToken => new Public(elementBuffer),
                RethrowsKeywordToken => new Rethrows(elementBuffer),
                StaticKeywordToken => new Static(elementBuffer),
                StructKeywordToken => new Struct(elementBuffer),
                SubscriptKeywordToken => new Subscript(elementBuffer),
                TypealiasKeywordToken => new TypeAliasKeyword(elementBuffer),
                VarKeywordToken => new Var(elementBuffer),
                SafeKeywordToken => new Safe(elementBuffer),
                UnsafeKeywordToken => new Unsafe(elementBuffer),
                MacroKeywordToken => new Macro(elementBuffer),
                BreakKeywordToken => new Break(elementBuffer),
                CaseKeywordToken => new Case(elementBuffer),
                CatchKeywordToken => new Catch(elementBuffer),
                ContinueKeywordToken => new Continue(elementBuffer),
                DefaultKeywordToken => new Default(elementBuffer),
                DeferKeywordToken => new Defer(elementBuffer),
                DoKeywordToken => new Do(elementBuffer),
                ElseKeywordToken => new Else(elementBuffer),
                FallthroughKeywordToken => new Fallthrough(elementBuffer),
                ForKeywordToken => new For(elementBuffer),
                GuardKeywordToken => new Guard(elementBuffer),
                IfKeywordToken => new If(elementBuffer),
                InKeywordToken => new In(elementBuffer),
                RepeatKeywordToken => new Repeat(elementBuffer),
                ReturnKeywordToken => new Return(elementBuffer),
                SwitchKeywordToken => new Switch(elementBuffer),
                ThrowKeywordToken => new Throw(elementBuffer),
                WhereKeywordToken => new Where(elementBuffer),
                WhileKeywordToken => new While(elementBuffer),
                AnyLowercaseKeywordToken => new AnyLowercase(elementBuffer),
                AnyUppercaseKeywordToken => new AnyUppercase(elementBuffer),
                AsKeywordToken => new As(elementBuffer),
                AwaitKeywordToken => new Await(elementBuffer),
                FalseLiteralToken => new FalseBooleanLiteral(elementBuffer),
                IsKeywordToken => new Is(elementBuffer),
                NilLiteralToken => new NilLiteral(elementBuffer),
                SelfLowercaseKeywordToken => new SelfLowercase(elementBuffer),
                SelfUppercaseKeywordToken => new Self(elementBuffer),
                SuperKeywordToken => new Super(elementBuffer),
                ThrowsKeywordToken => new Throws(elementBuffer),
                TrueLiteralToken => new TrueBooleanLiteral(elementBuffer),
                TryKeywordToken => new Try(elementBuffer),
                UnderscoreTokenKeyword => new Underscore(elementBuffer),
                ReservedAvailableKeywordToken => new ReservedAvailableKeyword(elementBuffer),
                ReservedColorLiteralKeywordToken => new ReservedColorLiteralKeyword(elementBuffer),
                ElseDirectiveKeywordToken => new ElseDirective(elementBuffer),
                ElseIfDirectiveKeywordToken => new ElseIfDirective(elementBuffer),
                EndIfDirectiveKeywordToken => new EndIfDirective(elementBuffer),
                ReservedFileLiteralKeywordToken => new ReservedFileLiteralKeyword(elementBuffer),
                IfDirectiveKeywordToken => new IfDirective(elementBuffer),
                ReservedImageLiteralKeywordToken => new ReservedImageLiteralKeyword(elementBuffer),
                ReservedKeyPathKeywordToken => new KeyPathKeyword(elementBuffer),
                ReservedSelectorKeywordToken => new SelectorKeyword(elementBuffer),
                ReservedSourceLocationKeywordToken => new ReservedSourceLocationKeyword(elementBuffer),
                ReservedUnavailableKeywordToken => new ReservedUnavailableKeyword(elementBuffer),
                PreviouslyReservedColumnKeywordToken => new LegacyColumn(elementBuffer),
                PreviouslyReservedDsoHandleKeywordToken => new LegacyDsoHandle(elementBuffer),
                PreviouslyReservedErrorKeywordToken => new ErrorDirective(elementBuffer),
                PreviouslyReservedFileIdKeywordToken => new LegacyFileId(elementBuffer),
                PreviouslyReservedFilePathKeywordToken => new LegacyFilePath(elementBuffer),
                PreviouslyReservedFileKeywordToken => new LegacyFile(elementBuffer),
                PreviouslyReservedFunctionKeywordToken => new LegacyFunction(elementBuffer),
                PreviouslyReservedLineKeywordToken => new LegacyLine(elementBuffer),
                PreviouslyReservedWarningKeywordToken => new WarningDirective(elementBuffer),
                UnmatchedHashtagToken => new UnmatchedHashtag(elementBuffer),
                InvalidToken => ParseInvalidElement(lexer, elementBuffer),
                _ => new UnexpectedParserStateNode(elementBuffer, tokenNodeType)
            };

            return new BalancedToken(buffer, [element], element);
        }

        private static IBalancedToken EatStringLiteral(IEditableBuffer parentBuffer, int offset, SwiftLexer lexer)
        {
            throw new NotImplementedException(); // TODO: Will complete this one after string literal parsing in the main parser
        }

        private static bool IsAcceptedOpeningBraceForAttributeParsing(SwiftLexer lexer, Settings.ISwiftParsingSettings parsingSettings)
        {
            /*bool acceptsSquareBrackets =
                parsingSettings.Attributes.GetAttributeParsingBracketsAcceptedVariantsPolicy is Settings.ISwiftParsingSettings.ParenthesisBracketAcceptedVariants
                    .AcceptsBracketsAndBracesAndParenthesis;*/
            bool acceptsSquareBrackets =
                parsingSettings.Attributes.AttributeBracePolicies.EntrySettings.OpeningSquareBracketPolicy is
                    BraceEntrySettings.AcceptancePolicy.Always
                    or BraceEntrySettings.AcceptancePolicy
                        .OnlyIfCouldNotBeInterpretedAsOtherRequiredConstructBecauseMissingSyntaxElement;
            bool isNonStandardOpeningBrace = lexer.TokenType is OpeningSquareBracketToken or OpeningCurlyBraceToken;

            // TODO: Refactor this attribute parser
            return lexer.TokenType is OpeningParenthesisToken || acceptsSquareBrackets && isNonStandardOpeningBrace;
        }

        private static bool IsInappropriateClosingBraceToleratedForAttributeParsing(SwiftLexer lexer, Settings.ISwiftParsingSettings parsingSettings)
        {
            bool isClosingParenthesis = lexer.TokenType is ClosingParenthesisToken;
            bool isClosingSquareBracket = lexer.TokenType is ClosingSquareBracketToken;
            bool isClosingCurlyBrace = lexer.TokenType is ClosingCurlyBraceToken;
            bool isExtraPunctuator = lexer.TokenType is AmpersandToken or ColonToken or CommaToken or EqualsToken or ExclamationMarkToken or HashToken
                or PeriodToken or QuestionMarkToken;
            bool isSemicolon = lexer.TokenType is SemicolonToken;

            bool acceptsClosingParenthesis = lexer.TokenType is ClosingParenthesisToken &&
                                             parsingSettings.GetAttributeParsingAcceptedMalformedEntryPointsPolicy.AcceptsClosingParenthesis;

            bool acceptsClosingSquareBracket = lexer.TokenType is ClosingParenthesisToken &&
                                               parsingSettings.GetAttributeParsingAcceptedMalformedEntryPointsPolicy.AcceptsClosingSquareBracket;

            bool acceptsClosingCurlyBrace = lexer.TokenType is ClosingParenthesisToken &&
                                            parsingSettings.GetAttributeParsingAcceptedMalformedEntryPointsPolicy.AcceptsClosingCurlyBrace;

            bool acceptsExtraPunctuator = lexer.TokenType is ClosingParenthesisToken &&
                                          parsingSettings.GetAttributeParsingAcceptedMalformedEntryPointsPolicy.AcceptsExtraPunctuators;

            bool acceptsSemicolon = lexer.TokenType is ClosingParenthesisToken &&
                                    parsingSettings.GetAttributeParsingAcceptedMalformedEntryPointsPolicy.AcceptSemicolons;

            return isClosingParenthesis && acceptsClosingParenthesis || isClosingSquareBracket && acceptsClosingSquareBracket ||
                   isClosingCurlyBrace && acceptsClosingCurlyBrace || isExtraPunctuator && acceptsExtraPunctuator || isSemicolon && acceptsSemicolon;
        }

        private static bool IsAcceptedOpeningBraceForAttributeParsingGivenInappropriatePrior(SwiftLexer lexer, Settings.ISwiftParsingSettings parsingSettings)
        {
            bool isOpeningParenthesis = lexer.TokenType is OpeningParenthesisToken;
            bool isOpeningSquareBracket = lexer.TokenType is OpeningSquareBracketToken;
            bool isOpeningCurlyBrace = lexer.TokenType is OpeningCurlyBraceToken;

            if (!parsingSettings.GetAttributeParsingAcceptedMalformedEntryPointsPolicy.AcceptIncorrectFollowupIfToleratedByEntrySetting)
            {
                return isOpeningParenthesis;
            }

            return isOpeningParenthesis || isOpeningSquareBracket || isOpeningCurlyBrace;
        }

        private static bool ShouldIncludeClosingBraceInAttributeIfNoAcceptableFollowup(TokenNodeType potentiallyClosingBraceToken,
            Settings.ISwiftParsingSettings parsingSettings)
        {
            if (!parsingSettings.GetAttributeParsingAcceptedMalformedEntryPointsPolicy.IncludeMalformedClosingBraceIfNoAcceptedFollowup)
            {
                return false;
            }

            if (potentiallyClosingBraceToken is ClosingParenthesisToken)
            {
                return true;
            }

            if (!parsingSettings.GetAttributeParsingAcceptedMalformedEntryPointsPolicy.AcceptIncorrectClosingBraceIfNoAcceptedFollowup)
            {
                return false;
            }

            bool isClosingSquareBracket = potentiallyClosingBraceToken is ClosingSquareBracketToken;
            bool isClosingCurlyBrace = potentiallyClosingBraceToken is ClosingCurlyBraceToken;

            return isClosingSquareBracket || isClosingCurlyBrace;
        }

        private static SwiftLeafNode<SwiftCompositeNode>? BuildPriorInappropriateElement(TokenNodeType inappropriateToken,
            IEditableBuffer inappropriateElementBuffer)
        {
            return inappropriateToken switch
            {
                ClosingParenthesisToken => new ClosingParenthesis(inappropriateElementBuffer),
                ClosingSquareBracketToken => new ClosingSquareBracket(inappropriateElementBuffer),
                ClosingCurlyBraceToken => new ClosingCurlyBrace(inappropriateElementBuffer),
                AmpersandToken => new Ampersand(inappropriateElementBuffer),
                ColonToken => new Colon(inappropriateElementBuffer),
                CommaToken => new Comma(inappropriateElementBuffer),
                EqualsToken => new Equal(inappropriateElementBuffer),
                ExclamationMarkToken => new ExclamationMark(inappropriateElementBuffer),
                HashToken => new Hash(inappropriateElementBuffer),
                PeriodToken => new Period(inappropriateElementBuffer),
                QuestionMarkToken => new QuestionMark(inappropriateElementBuffer),
                SemicolonToken => new Semicolon(inappropriateElementBuffer),
                _ => null
            };
        }

        private static ISwiftPunctuator? BuildInappropriateStartElement(TokenNodeType inappropriateToken, IEditableBuffer inappropriateElementBuffer)
        {
            return inappropriateToken switch
            {
                OpeningSquareBracketToken => new OpeningSquareBracket(inappropriateElementBuffer),
                OpeningCurlyBraceToken => new OpeningCurlyBrace(inappropriateElementBuffer),
                _ => null
            };
        }

        [SuppressMessage("ReSharper", "ArrangeRedundantParentheses")]
        private static Func<TokenNodeType, bool> EndOfWalkingConditionGenerator(BlockKind currentBlockKind, bool isTopLevel,
            Settings.ISwiftParsingSettings settings)
        {
            if (!isTopLevel)
            {
                return token => (token is OpeningParenthesisToken or OpeningSquareBracketToken or OpeningCurlyBraceToken ||
                                 CalculateIfIsMatchingClosingBrace()(token));
            }

            Settings.ISwiftParsingSettings.AttributeParsingEndSettings attributeEndPolicy = settings.GetAttributeParsingEndSettingsPolicy;
            Settings.ISwiftParsingSettings.AttributeParsingEndSettings.AcceptedEnd endPolicy = settings.GetAttributeParsingEndSettingsPolicy.AcceptedEndPolicy;
            Func<TokenNodeType, bool> endPolicyCheckPolicy = endPolicy switch
            {
                Settings.ISwiftParsingSettings.AttributeParsingEndSettings.AcceptedEnd.Matching => (token =>
                    token is OpeningParenthesisToken or OpeningSquareBracketToken or OpeningCurlyBraceToken || CalculateIfIsMatchingClosingBrace()(token)),
                Settings.ISwiftParsingSettings.AttributeParsingEndSettings.AcceptedEnd.OnlyParenthesis => (token =>
                    token is OpeningParenthesisToken or OpeningSquareBracketToken or OpeningCurlyBraceToken or ClosingParenthesisToken),
                Settings.ISwiftParsingSettings.AttributeParsingEndSettings.AcceptedEnd.MatchingOrParenthesisIfWouldBeMatch => (token =>
                    token is OpeningParenthesisToken or OpeningSquareBracketToken or OpeningCurlyBraceToken or ClosingParenthesisToken ||
                    CalculateIfIsMatchingClosingBrace()(token)),
                _ => throw new ArgumentOutOfRangeException(nameof(endPolicy), endPolicy, null)
            };

            if (attributeEndPolicy.StopIfDetectedOtherConstructEvenIfUnterminated)
            {
                return token => token is not SwiftTokenNodeType && endPolicyCheckPolicy(token);
            }

            return token => token is not SwiftTokenNodeType || endPolicyCheckPolicy(token) || ShouldStopBecauseOfEndingConstruct(token);

            Func<TokenNodeType, bool> CalculateIfIsMatchingClosingBrace()
            {
                return currentBlockKind switch
                {
                    BlockKind.Parenthesis => (token => token is ClosingParenthesisToken),
                    BlockKind.SquareBracket => (token => token is ClosingSquareBracketToken),
                    BlockKind.CurlyBrace => (token => token is ClosingCurlyBraceToken),
                    _ => throw new ArgumentOutOfRangeException(nameof(currentBlockKind), currentBlockKind, null)
                };
            }
        }

        private static bool ShouldStopBecauseOfEndingConstruct(TokenNodeType token)
        {
            bool isEndingKeyword = token is SwiftKeywordToken and not UnderscoreTokenKeyword and not IContextSensitiveKeywordToken;
            return token is MarkerToken or SemicolonToken or AtToken || isEndingKeyword;
        }
    }
}
