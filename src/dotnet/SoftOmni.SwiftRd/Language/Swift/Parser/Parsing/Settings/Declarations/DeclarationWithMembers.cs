using System.Collections.Generic;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Keywords;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct DeclarationWithMembers(
    MismatchedAttributeAndDeclarationModifiers mismatchedAttributeAndDeclarationModifiers,
    BracePolicy bracePolicy,
    DeclarationWithMembers.WhitespacePolicies whitespacePolicy,
    Functions localFunctionPolicies,
    Classes localClassPolicies,
    Structures localStructuresPolicies,
    Protocols localProtocolsPolicies,
    Typealiases localTypealiasesPolicies,
    Enums localEnumPolicies,
    Extensions localExtensionsPolicies,
    PropertyPolicies localPropertyPolicies,
    bool allowRawStatementsDirectly,
    bool allowRawStatementsInUnmarkedInnerScopes,
    bool allowMisplacedName,
    DeclarationWithMembers.MultipleNames multipleNamePolicy,
    bool treatColonInsideGenericsAsTypeInheritanceIntroducer,
    bool alwaysAllowInheritanceClause,
    bool allowNonConflictingMingledKeywords)
{
    public MismatchedAttributeAndDeclarationModifiers MismatchedAttributeAndDeclarationModifiers { get; } =
        mismatchedAttributeAndDeclarationModifiers;

    public BracePolicy BracePolicy { get; } = bracePolicy;

    public WhitespacePolicies WhitespacePolicy { get; } = whitespacePolicy;

    public Functions LocalFunctionPolicies { get; } = localFunctionPolicies;

    public Classes LocalClassPolicies { get; } = localClassPolicies;

    public Structures LocalStructuresPolicies { get; } = localStructuresPolicies;

    public Protocols LocalProtocolsPolicies { get; } = localProtocolsPolicies;

    public Typealiases LocalTypealiasesPolicies { get; } = localTypealiasesPolicies;

    public Enums LocalEnumPolicies { get; } = localEnumPolicies;

    public Extensions LocalExtensionsPolicies { get; } = localExtensionsPolicies;

    public PropertyPolicies LocalPropertyPolicies { get; } = localPropertyPolicies;

    public bool AllowRawStatementsDirectly { get; } = allowRawStatementsDirectly;

    public bool AllowRawStatementsInUnmarkedInnerScopes { get; } = allowRawStatementsInUnmarkedInnerScopes;

    public bool AllowMisplacedName { get; } = allowMisplacedName;

    public MultipleNames MultipleNamePolicy { get; } = multipleNamePolicy;

    public bool TreatColonInsideGenericsAsTypeInheritanceIntroducer { get; } = treatColonInsideGenericsAsTypeInheritanceIntroducer;

    public bool AlwaysAllowInheritanceClause { get; } = alwaysAllowInheritanceClause;
    
    public bool AllowNonConflictingMingledKeywords { get; } = allowNonConflictingMingledKeywords;
    
    private readonly Dictionary<SwiftKeywordToken, Imports.KeywordRestriction>
        _allowedIllegalKeywordsAfterKindBeforeGenericsBeforeFirstName;
    
    private readonly Dictionary<SwiftKeywordToken, Imports.KeywordRestriction>
        _allowedIllegalKeywordsAfterKindBeforeGenericsAfterFirstName;

    private readonly Dictionary<PunctuatorToken, Imports.PunctuatorRestriction>
        _allowedPunctuatorsAfterKindBeforeGenericsBeforeFirstName;

    private readonly Dictionary<PunctuatorToken, Imports.PunctuatorRestriction>
        _allowedPunctuatorsAfterKindBeforeGenericsAfterFirstName;

    public IReadOnlyDictionary<SwiftKeywordToken, Imports.KeywordRestriction>
        AllowedIllegalKeywordsAfterKindBeforeGenericsBeforeFirstName =>
        _allowedIllegalKeywordsAfterKindBeforeGenericsBeforeFirstName;

    public IReadOnlyDictionary<SwiftKeywordToken, Imports.KeywordRestriction>
        AllowedIllegalKeywordsAfterKindBeforeGenericsAfterFirstName =>
        _allowedIllegalKeywordsAfterKindBeforeGenericsAfterFirstName;

    public IReadOnlyDictionary<PunctuatorToken, Imports.PunctuatorRestriction>
        AllowedPunctuatorsAfterKindBeforeGenericsBeforeFirstName =>
        _allowedPunctuatorsAfterKindBeforeGenericsBeforeFirstName;

    public IReadOnlyDictionary<PunctuatorToken, Imports.PunctuatorRestriction>
        AllowedPunctuatorsAfterKindBeforeGenericsAfterFirstName =>
        _allowedPunctuatorsAfterKindBeforeGenericsAfterFirstName;
    
    public bool AllowMismatchedFinalsAndClasses { get; }
    
    public bool AllowMultipleFinals { get; }

    public readonly struct WhitespacePolicies(
        WhitespacePolicy attributeAccessLevelModifierIndividual,
        WhitespacePolicy attributeAccessLevelModifierOverall,
        WhitespacePolicy elementKeywordPriorIndividual,
        WhitespacePolicy elementKeywordPastToNameIndividual,
        WhitespacePolicy elementKeywordPastToNext,
        WhitespacePolicy genericsInheritanceSeparationIndividual,
        WhitespacePolicy genericsInheritanceSeparationOverall,
        WhitespacePolicy priorToBody,
        WhitespacePolicy bodyInner,
        WhitespacePolicy declarationMemberToDeclarationMember,
        WhitespacePolicy declarationMemberToStatementMember,
        WhitespacePolicy declarationMemberToConditionalCompilationMember,
        WhitespacePolicy statementMemberToStatementMember,
        WhitespacePolicy statementMemberToConditionalCompilationMember,
        WhitespacePolicy conditionalCompilationToConditionalCompilationMember)
    {
        public WhitespacePolicy AttributeAccessLevelModifierIndividual { get; } = attributeAccessLevelModifierIndividual;

        public WhitespacePolicy AttributeAccessLevelModifierOverall { get; } = attributeAccessLevelModifierOverall;

        public WhitespacePolicy ElementKeywordPriorIndividual { get; } = elementKeywordPriorIndividual;

        public WhitespacePolicy ElementKeywordPastToNameIndividual { get; } = elementKeywordPastToNameIndividual;

        public WhitespacePolicy ElementKeywordPastToNext { get; } = elementKeywordPastToNext;

        public WhitespacePolicy GenericsInheritanceSeparationIndividual { get; } = genericsInheritanceSeparationIndividual;

        public WhitespacePolicy GenericsInheritanceSeparationOverall { get; } = genericsInheritanceSeparationOverall;

        public WhitespacePolicy PriorToBody { get; } = priorToBody;
        
        public WhitespacePolicy BodyInner { get; } = bodyInner;

        public WhitespacePolicy DeclarationMemberToDeclarationMember { get; } = declarationMemberToDeclarationMember;

        public WhitespacePolicy DeclarationMemberToStatementMember { get; } = declarationMemberToStatementMember;

        public WhitespacePolicy DeclarationMemberToConditionalCompilationMember { get; } = declarationMemberToConditionalCompilationMember;

        public WhitespacePolicy StatementMemberToStatementMember { get; } = statementMemberToStatementMember;

        public WhitespacePolicy StatementMemberToConditionalCompilationMember { get; } = statementMemberToConditionalCompilationMember;

        public WhitespacePolicy ConditionalCompilationToConditionalCompilationMember { get; } = conditionalCompilationToConditionalCompilationMember;
    }

    public enum MultipleNames
    {
        AcceptFirstAlways,
        AlwaysAccept,
        AcceptFirstOnlyIfNoBodyAllIfBodyOnly,
        AcceptFirstOnlyIfNoBodyAllIfBodyOrGenericParameterOrWhereClause,
    }
}
