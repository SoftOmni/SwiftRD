using System;
using System.Collections.Generic;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Keywords;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;
using WhitespacePolicyType = SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace.WhitespacePolicy;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct Imports
{
    public bool ConsiderInappropriateActorDeclarationAsKindSpecifier { get; }

    public bool AcceptSwappedImportKeywordAndImportKindAsImport { get; }

    public bool AcceptImportKindAfterImportPathIfDoesNotHaveBodyOrSubstantialDeclaration { get; }
    
    public bool AcceptLeadingSeparatePunctuatorsBeforeImportKindSpecifier { get; }

    public InappropriateKeywordBehavior InappropriateKeywordBehaviorPolicy { get; }

    public LocalWhitespacePolicies WhitespacePolicies { get; }

    public MaximumElementLimit MaximumNumberOfConsecutiveImportKeywordsLimit { get; }

    private readonly Dictionary<SwiftKeywordToken, KeywordRestriction>
        _allowedIllegalKeywords;

    private readonly Dictionary<PunctuatorToken, PunctuatorRestriction>
        _allowedLeadingPunctuators;

    private readonly Dictionary<PunctuatorToken, PunctuatorRestriction>
        _allowedPunctuators;

    private readonly Dictionary<PunctuatorToken, PunctuatorRestriction>
        _allowedTrailingPunctuators;

    public Imports(bool considerInappropriateActorDeclarationAsKindSpecifier,
        InappropriateKeywordBehavior inappropriateKeywordBehavior,
        bool allowsTrailingPeriods, bool acceptSwappedImportKeywordAndImportKindAsImport,
        LocalWhitespacePolicies whitespacePolicies)
    {
        ConsiderInappropriateActorDeclarationAsKindSpecifier = considerInappropriateActorDeclarationAsKindSpecifier;
        InappropriateKeywordBehaviorPolicy = inappropriateKeywordBehavior;
        AcceptSwappedImportKeywordAndImportKindAsImport = acceptSwappedImportKeywordAndImportKindAsImport;
        WhitespacePolicies = whitespacePolicies;

        _allowedTrailingPunctuators = [];
    }

    public Imports(bool considerInappropriateActorDeclarationAsKindSpecifier,
        InappropriateKeywordBehavior inappropriateKeywordBehavior,
        MaximumElementLimit maxNumberAllowedTrailingPeriods, bool acceptSwappedImportKeywordAndImportKindAsImport,
        LocalWhitespacePolicies whitespacePolicies)
    {
        ConsiderInappropriateActorDeclarationAsKindSpecifier = considerInappropriateActorDeclarationAsKindSpecifier;
        InappropriateKeywordBehaviorPolicy = inappropriateKeywordBehavior;
        AcceptSwappedImportKeywordAndImportKindAsImport = acceptSwappedImportKeywordAndImportKindAsImport;
        WhitespacePolicies = whitespacePolicies;

        _allowedTrailingPunctuators = [];
    }

    public Imports(bool considerInappropriateActorDeclarationAsKindSpecifier,
        InappropriateKeywordBehavior inappropriateKeywordBehavior,
        MaximumElementLimit maxNumberAllowedTrailingPeriods,
        Dictionary<PunctuatorToken, int> allowedTrailingPunctuatorsIfIdentifierAfter,
        bool acceptSwappedImportKeywordAndImportKindAsImport, LocalWhitespacePolicies whitespacePolicies)
    {
        if (allowedTrailingPunctuatorsIfIdentifierAfter.ContainsKey(SwiftTokens.PeriodToken))
        {
            throw new ArgumentException(
                "Cannot specify period quantity in allowed trailing punctuators, use the dedicated parameter instead",
                nameof(allowedTrailingPunctuatorsIfIdentifierAfter));
        }

        ConsiderInappropriateActorDeclarationAsKindSpecifier = considerInappropriateActorDeclarationAsKindSpecifier;
        InappropriateKeywordBehaviorPolicy = inappropriateKeywordBehavior;
        AcceptSwappedImportKeywordAndImportKindAsImport = acceptSwappedImportKeywordAndImportKindAsImport;
        WhitespacePolicies = whitespacePolicies;

        _allowedTrailingPunctuators = [];
        foreach (KeyValuePair<PunctuatorToken, int> allowedTrailingPunctuatorKeyValuePair in
                 allowedTrailingPunctuatorsIfIdentifierAfter)
        {
            _allowedTrailingPunctuators.Add(allowedTrailingPunctuatorKeyValuePair.Key,
                allowedTrailingPunctuatorKeyValuePair.Value);
        }
    }

    public Imports(bool considerInappropriateActorDeclarationAsKindSpecifier,
        InappropriateKeywordBehavior inappropriateKeywordBehavior,
        bool allowsTrailingPeriods, Dictionary<PunctuatorToken, int> allowedTrailingPunctuatorsIfIdentifierAfter,
        bool acceptSwappedImportKeywordAndImportKindAsImport, LocalWhitespacePolicies whitespacePolicies)
    {
        if (allowedTrailingPunctuatorsIfIdentifierAfter.ContainsKey(SwiftTokens.PeriodToken))
        {
            throw new ArgumentException(
                "Cannot specify period quantity in allowed trailing punctuators, use the dedicated parameter instead",
                nameof(allowedTrailingPunctuatorsIfIdentifierAfter));
        }

        ConsiderInappropriateActorDeclarationAsKindSpecifier = considerInappropriateActorDeclarationAsKindSpecifier;
        InappropriateKeywordBehaviorPolicy = inappropriateKeywordBehavior;
        AcceptSwappedImportKeywordAndImportKindAsImport = acceptSwappedImportKeywordAndImportKindAsImport;
        WhitespacePolicies = whitespacePolicies;

        _allowedTrailingPunctuators = [];
        foreach (KeyValuePair<PunctuatorToken, int> allowedTrailingPunctuatorKeyValuePair in
                 allowedTrailingPunctuatorsIfIdentifierAfter)
        {
            _allowedTrailingPunctuators.Add(allowedTrailingPunctuatorKeyValuePair.Key,
                allowedTrailingPunctuatorKeyValuePair.Value);
        }
    }

    public IReadOnlyDictionary<SwiftKeywordToken, KeywordRestriction> AllowedIllegalKeywords =>
        _allowedIllegalKeywords;

    public IReadOnlyDictionary<PunctuatorToken, PunctuatorRestriction> AllowedLeadingPunctuators =>
        _allowedLeadingPunctuators;

    public IReadOnlyDictionary<PunctuatorToken, PunctuatorRestriction> AllowedPunctuators =>
        _allowedPunctuators;

    public IReadOnlyDictionary<PunctuatorToken, PunctuatorRestriction> AllowedTrailingPunctuators => _allowedTrailingPunctuators;

    public enum InappropriateKeywordBehavior
    {
        Tolerate,
        EndParsingOfImport
    }

    public static Imports Default()
    {
        return new Imports(considerInappropriateActorDeclarationAsKindSpecifier: true,
            InappropriateKeywordBehavior.EndParsingOfImport,
            maxNumberAllowedTrailingPeriods: MaximumElementLimit.CreateAllowedValue(3),
            acceptSwappedImportKeywordAndImportKindAsImport: true,
            whitespacePolicies: LocalWhitespacePolicies.DefaultWhitespacePolicies());
    }

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy attributesImportWhitespacePolicy,
        WhitespacePolicy importImportKindWhitespacePolicy,
        WhitespacePolicy importKindImportPathWhitespacePolicy,
        WhitespacePolicy importImportPathWhitespacePolicy,
        WhitespacePolicy importImportPathOverallWhitespacePolicy,
        WhitespacePolicy identifierToPeriodWhitespacePolicy,
        WhitespacePolicy identifierToIncorrectPunctuatorWhitespacePolicy,
        WhitespacePolicy periodToIdentifierWhitespacePolicy,
        WhitespacePolicy incorrectPunctuatorToIdentifierWhitespacePolicy,
        WhitespacePolicy identifierToIdentifierWithPeriodOverallWhitespacePolicy,
        WhitespacePolicy identifierToIdentifierWithIncorrectPunctuatorOverallWhitespacePolicy)
    {
        public WhitespacePolicy PunctuatorToPunctuatorsLeadingDirectPolicy { get; }

        public WhitespacePolicy PunctuatorToPunctuatorsLeadingOverallPolicy { get; }

        public WhitespacePolicy AttributesImportWhitespacePolicy { get; } = attributesImportWhitespacePolicy;

        public WhitespacePolicy ImportImportKindWhitespacePolicy { get; } = importImportKindWhitespacePolicy;

        public WhitespacePolicy ImportKindImportPathWhitespacePolicy { get; } = importKindImportPathWhitespacePolicy;

        public WhitespacePolicy ImportImportPathWhitespacePolicy { get; } = importImportPathWhitespacePolicy;

        public WhitespacePolicy ImportImportPathOverallWhitespacePolicy { get; } =
            importImportPathOverallWhitespacePolicy;

        public WhitespacePolicy IdentifierToPeriodWhitespacePolicy { get; } = identifierToPeriodWhitespacePolicy;

        public WhitespacePolicy IdentifierToIncorrectPunctuatorWhitespacePolicy { get; } =
            identifierToIncorrectPunctuatorWhitespacePolicy;

        public WhitespacePolicy PeriodToIdentifierWhitespacePolicy { get; } = periodToIdentifierWhitespacePolicy;

        public WhitespacePolicy IncorrectPunctuatorToIdentifierWhitespacePolicy { get; } =
            incorrectPunctuatorToIdentifierWhitespacePolicy;

        public WhitespacePolicy IdentifierToIdentifierWithPeriodOverallWhitespacePolicy { get; } =
            identifierToIdentifierWithPeriodOverallWhitespacePolicy;

        public WhitespacePolicy IdentifierToIdentifierWithIncorrectPunctuatorOverallWhitespacePolicy { get; } =
            identifierToIdentifierWithIncorrectPunctuatorOverallWhitespacePolicy;

        public static LocalWhitespacePolicies DefaultWhitespacePolicies()
        {
            return new LocalWhitespacePolicies(WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance());
        }
    }

    public readonly struct PunctuatorRestriction(
        MaximumElementLimit perSpan,
        MaximumElementLimit consecutive,
        MaximumElementLimit overall) : IEquatable<PunctuatorRestriction>
    {
        public MaximumElementLimit PerSpan { get; } = perSpan;

        public MaximumElementLimit Consecutive { get; } = consecutive;

        public MaximumElementLimit Overall { get; } = overall;

        public bool Equals(PunctuatorRestriction other)
        {
            return PerSpan.Equals(other.PerSpan) && Consecutive.Equals(other.Consecutive) && Overall.Equals(other.Overall);
        }

        public override bool Equals(object? obj)
        {
            return obj is PunctuatorRestriction other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(PerSpan, Consecutive, Overall);
        }

        public bool IsNotAllowed()
        {
            return PerSpan.IsNotAllowed() || Consecutive.IsNotAllowed() || Overall.IsNotAllowed();
        }
    }

    public readonly struct KeywordRestriction(
        MaximumElementLimit consecutive,
        MaximumElementLimit overall) : IEquatable<KeywordRestriction>
    {
        public MaximumElementLimit Consecutive { get; } = consecutive;

        public MaximumElementLimit Overall { get; } = overall;

        public bool Equals(KeywordRestriction other)
        {
            return Consecutive.Equals(other.Consecutive) && Overall.Equals(other.Overall);
        }

        public override bool Equals(object? obj)
        {
            return obj is KeywordRestriction keywordRestriction && Equals(keywordRestriction);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Consecutive, Overall);
        }

        public bool IsNotAllowed()
        {
            return Consecutive.IsNotAllowed() || Overall.IsNotAllowed();
        }
    }
}
