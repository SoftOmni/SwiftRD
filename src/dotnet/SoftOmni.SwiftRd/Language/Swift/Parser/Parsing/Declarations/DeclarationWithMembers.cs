using System;
using System.Collections.Generic;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Identifiers;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Keywords;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes;
using SoftOmni.SwiftRd.Technology.Buffers;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing;

public partial class SwiftParser
{
    private ref struct DeclarationsWithMembersParser(
        SwiftParser parser,
        SwiftLexer lexer,
        SubEditableBuffer buffer,
        DeclarationWithMembersToBeCompleted declarationWithMembersToBeCompleted)
    {
        private SwiftParser Parser { get; } = parser;

        private SwiftLexer Lexer { get; } = lexer;

        private SubEditableBuffer Buffer { get; } = buffer;

        private int CurrentOffset { get; set; } = 0;

        private DeclarationWithMembersToBeCompleted DeclarationWithMembersToBeCompleted { get; } =
            declarationWithMembersToBeCompleted;

        private void
            ParseAfterRewindParseAfterApparentShapeOfDeclarationWithMembersWithoutSightOfKind()
        { }

        private void ParseAfterRewindParseAfterSightOfKindSight()
        { }

        private void ParseAfterDeclarationKindSight(AttributeGroup? attributeGroup)
        {
            if (attributeGroup is not null)
            {
                DeclarationWithMembersToBeCompleted.AttributeGroups.Add(attributeGroup);
            }

            AdvanceAndAddCommentsWhitespace(DeclarationWithMembersToBeCompleted.Buffer, CurrentOffset,
                DeclarationWithMembersToBeCompleted.Children,
                Lexer);

            bool valid;
            if (Lexer.TokenType is not IdentifierToken name)
            {
                valid = ParseAfterDeclarationKindSightNoIdentifierAfterKind();
            }
            
            

            DeclarationWithMembersToBeCompleted.FirstNameSeen = true;
        }

        private void ParseAfterElement()
        { }

        private void ParseEnd()
        { }

        private bool ParseAfterDeclarationKindSightNoIdentifierAfterKind()
        {
            bool valid;
            if (Lexer.TokenType is SwiftKeywordToken)
            {
                valid = EatDeclarationWithMemberKeywords(
                    ReturnCorrectSettingsBasedOnParseData(Parser.ParsingSettings)
                        .AllowedIllegalKeywordsAfterKindBeforeGenericsBeforeFirstName);
                if (!valid)
                {
                    BuildAstCompletedNode();
                }

                return valid;
            }

            if (Lexer.TokenType is PunctuatorToken and not OpeningAngleBracketToken and not ClosingAngleBracketToken)
            {
                valid = EatDeclarationWithMemberKeywords(
                    ReturnCorrectSettingsBasedOnParseData(Parser.ParsingSettings)
                        .AllowedIllegalKeywordsAfterKindBeforeGenericsBeforeFirstName);
                if (!valid)
                {
                    BuildAstCompletedNode();
                }

                return valid;
            }

            if (Lexer.TokenType is OpeningAngleBracketToken)
            {
                    
            }
            else if (Lexer.TokenType is ClosingAngleBracketToken)
            {
                    
            }
        }

        private void BuildAstCompletedNode()
        {
            
        }

        private DeclarationWithMembers ReturnCorrectSettingsBasedOnParseData(ISwiftParsingSettings parsingSettings)
        {
            return DeclarationWithMembersToBeCompleted.KindInformation switch
            {
                DeclarationWithMembersToBeCompleted.Kind.Unknown => parsingSettings.Declarations
                    .UnknownMembersWithDeclaration.GeneralSettings,
                DeclarationWithMembersToBeCompleted.Kind.Class => parsingSettings.Declarations.Classes.GeneralSettings,
                DeclarationWithMembersToBeCompleted.Kind.Structure => parsingSettings.Declarations.Structures
                    .GeneralSettings,
                DeclarationWithMembersToBeCompleted.Kind.Protocol => parsingSettings.Declarations.Protocols
                    .GeneralSettings,
                DeclarationWithMembersToBeCompleted.Kind.Actor => parsingSettings.Declarations.Actors.GeneralSettings,
                DeclarationWithMembersToBeCompleted.Kind.Extension => parsingSettings.Declarations.Extensions
                    .GeneralSettings,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private bool EatDeclarationWithMemberKeywords(
            IReadOnlyDictionary<SwiftKeywordToken, Imports.KeywordRestriction> allowedKeywords)
        {
            return EatKeywords(Lexer, CurrentOffset, DeclarationWithMembersToBeCompleted, allowedKeywords);
        }
    }
}