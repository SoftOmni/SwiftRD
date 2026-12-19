using System.Collections.Generic;
using JetBrains.ReSharper.Psi.Parsing;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Identifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Keywords;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.WhitespaceAndComments;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Imports;
using SoftOmni.SwiftRd.Technology.Buffers;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing;

public partial class SwiftParser
{
    private void DispatchToSpecificImportDeclarationParsingLogic(List<ISwiftNode<SwiftCompositeNode>> children,
        AttributeGroup? attributeGroup = null, SubEditableBuffer? attributeGroupAndElementBuffer = null)
    {
        if (_elementKindsStack.Peek() is ElementToBeCompletedKind.ImportDeclaration)
        {
            _elementKindsStack.Pop();
        }
        else
        {
            // TODO: Log me   
        }

        SubEditableBuffer buffer = attributeGroupAndElementBuffer ?? CreateNewBuffer();
        ImportParser importParser =
            new(this, CoreLexer, buffer, new ImportToBeCompleted(buffer, children, attributeGroup));
        ImportToBeCompleted importToBeCompleted = importParser.ParseFromStart(ParsingSettings);
    }

    private ref struct ImportParser(
        SwiftParser parser,
        SwiftLexer lexer,
        SubEditableBuffer buffer,
        ImportToBeCompleted importToBeCompleted)
    {
        private SwiftParser Parser { get; } = parser;

        private SwiftLexer Lexer { get; } = lexer;

        private SubEditableBuffer Buffer { get; } = buffer;

        private int CurrentOffset { get; set; } = 0;

        private ImportToBeCompleted ImportToBeCompleted { get; } = importToBeCompleted;

        public ImportToBeCompleted ParseFromStart(ISwiftParsingSettings settings)
        {
            bool @continue = ParseImportKeywordsWithImportsAtStart(settings);
            if (!@continue)
            {
                return ImportToBeCompleted;
            }

            Lexer.SavePositionState();
            int currentChildrenCount = ImportToBeCompleted.Children.Count;
            bool valid = EatImportDeclPunctuators(settings.Declarations.Imports.AllowedLeadingPunctuators);
            if (!valid)
            {
                BuildFinishedImportAstNode();
                return ImportToBeCompleted;
            }

            if (Lexer.TokenType is not IdentifierToken)
            {
                // TODO: Check if is import class <punctuators> as import <punctuators> class

                bool isNotImportKindKeyword = !IsSpecificDeclarationKeywordToken(Lexer.TokenType);
                bool containsOnlyWhitespaceAndComments =
                    ImportToBeCompleted.ContainsOnlyWhitespaceAndCommentsAfterIndex(ImportToBeCompleted.Children.Count -
                        currentChildrenCount);
                bool toleratesIsolatedPunctuatorsBeforeImportKindAfter = settings.Declarations.Imports
                    .AcceptLeadingSeparatePunctuatorsBeforeImportKindSpecifier;
                if (isNotImportKindKeyword || (!toleratesIsolatedPunctuatorsBeforeImportKindAfter &&
                                               !containsOnlyWhitespaceAndComments))
                {
                    ImportToBeCompleted.Children.RemoveRange(currentChildrenCount,
                        ImportToBeCompleted.Children.Count - currentChildrenCount);
                    Lexer.RestoreSavedState();

                    BuildFinishedImportAstNode();
                    return ImportToBeCompleted;
                }

                AdvanceAndAddCommentsWhitespace(ImportToBeCompleted.Buffer, ImportToBeCompleted.Children.Count,
                    ImportToBeCompleted.Children,
                    Lexer);

                if (!IsSpecificDeclarationKeywordToken(Lexer.TokenType))
                {
                    ImportToBeCompleted.Children.RemoveRange(currentChildrenCount,
                        ImportToBeCompleted.Children.Count - currentChildrenCount);
                    Lexer.RestoreSavedState();

                    BuildFinishedImportAstNode();
                    return ImportToBeCompleted;
                }

                valid = EatImportDeclKeywords(settings.Declarations.Imports.AllowedIllegalKeywords);
                if (!valid)
                {
                    Lexer.RestoreSavedState();
                    BuildFinishedImportAstNode();

                    return ImportToBeCompleted;
                }
                // TODO: Think when I have energy
            }

            EatImportDeclPunctuators(settings.Declarations.Imports.AllowedPunctuators);
            EatImportDeclPunctuators(settings.Declarations.Imports.AllowedTrailingPunctuators);
        }

        private bool EatImportDeclPunctuators(IReadOnlyDictionary<PunctuatorToken, Imports.PunctuatorRestriction> allowedPunctuators)
        {
            return EatPunctuators(Lexer, CurrentOffset, ImportToBeCompleted, allowedPunctuators);
        }

        private bool EatImportDeclKeywords(IReadOnlyDictionary<SwiftKeywordToken, Imports.KeywordRestriction> 
            allowedKeywords)
        {
            return EatKeywords(Lexer, CurrentOffset, ImportToBeCompleted, allowedKeywords);
        }

        private bool ParseImportKeywordsWithImportsAtStart(ISwiftParsingSettings settings)
        {
            int numberOfConsecutiveImports = 0;
            if (Lexer.TokenType is ImportKeywordToken)
            {
                Import mainImport = new(new SubEditableBuffer(Buffer, CurrentOffset, Lexer.TokenLength));
                ImportToBeCompleted.MainImport = mainImport;
                ImportToBeCompleted.Children.Add(mainImport);

                AdvanceAndAddCommentsWhitespace(Buffer, CurrentOffset, ImportToBeCompleted.Children, Lexer);
                numberOfConsecutiveImports++;
            }

            while (Lexer.TokenType is ImportKeywordToken &&
                   settings.Declarations.Imports.MaximumNumberOfConsecutiveImportKeywordsLimit.IsAllowed(
                       numberOfConsecutiveImports))
            {
                Import consecutiveImport = new(new SubEditableBuffer(Buffer, CurrentOffset, Lexer.TokenLength));
                ImportToBeCompleted.Children.Add(consecutiveImport);

                AdvanceAndAddCommentsWhitespace(Buffer, CurrentOffset, ImportToBeCompleted.Children, Lexer);
                numberOfConsecutiveImports++;
            }

            if (Lexer.TokenType is not ImportKeywordToken)
            {
                return true;
            }

            // This means that this import will be treated as a separate import declaration
            BuildFinishedImportAstNode();
            return false;
        }

        
        private bool ParseImport()
        {
            
        }

        private static bool IsSpecificDeclarationKeywordToken(TokenNodeType? tokenNodeType)
        {
            return tokenNodeType is TypealiasKeywordToken or StructKeywordToken or ClassKeywordToken or EnumKeywordToken
                or ProtocolLowercaseKeywordToken or LetKeywordToken or VarKeywordToken or FuncKeywordToken;
        }

        private void BuildFinishedImportAstNode(IImportPath? importPath = null)
        {
            ImportToBeCompleted.ImportDeclaration = new ImportDeclaration(
                ImportToBeCompleted.Buffer,
                ImportToBeCompleted.Children,
                ImportToBeCompleted.Attributes,
                ImportToBeCompleted.MainImport,
                importPath: importPath);
        }
    }
}