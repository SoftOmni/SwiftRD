using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Attributes;

public readonly struct Attributes
{
    public BracePolicy AttributeBracePolicies { get; }
    
    public ISwiftParsingSettings.ParenthesisBracketAcceptedVariants GetAttributeParsingBracketsAcceptedVariantsPolicy { get; }
    
    public readonly struct AttributeParsingAcceptedMalformedEntryPoints(
        bool acceptIncorrectFollowupIfToleratedByEntrySetting,
        bool includeMalformedClosingBraceIfNoAcceptedFollowup,
        bool acceptIncorrectClosingBraceIfNoAcceptedFollowup,
        bool acceptsClosingParenthesis,
        bool acceptsClosingSquareBracket,
        bool acceptsClosingCurlyBrace,
        bool acceptsExtraPunctuators,
        bool acceptsSemicolons)
    {
        public bool AcceptIncorrectFollowupIfToleratedByEntrySetting { get; } = acceptIncorrectFollowupIfToleratedByEntrySetting;

        public bool IncludeMalformedClosingBraceIfNoAcceptedFollowup { get; } = includeMalformedClosingBraceIfNoAcceptedFollowup;

        public bool AcceptIncorrectClosingBraceIfNoAcceptedFollowup { get; } = acceptIncorrectClosingBraceIfNoAcceptedFollowup;

        public bool AcceptsClosingParenthesis { get; } = acceptsClosingParenthesis;

        public bool AcceptsClosingSquareBracket { get; } = acceptsClosingSquareBracket;

        public bool AcceptsClosingCurlyBrace { get; } = acceptsClosingCurlyBrace;

        public bool AcceptsExtraPunctuators { get; } = acceptsExtraPunctuators;

        public bool AcceptSemicolons { get; } = acceptsSemicolons;

        public AttributeParsingAcceptedMalformedEntryPoints(bool acceptIncorrectFollowupIfToleratedByEntrySetting,
            bool includeMalformedClosingBraceIfNoAcceptedFollowup, bool acceptIncorrectClosingBraceIfNoAcceptedFollowup,
            bool acceptsClosingParenthesis, bool acceptsClosingSquareBracketAndCurlyBrace, bool acceptsExtraPunctuators, bool acceptsSemicolons)
            : this(acceptIncorrectFollowupIfToleratedByEntrySetting, includeMalformedClosingBraceIfNoAcceptedFollowup,
                acceptIncorrectClosingBraceIfNoAcceptedFollowup, acceptsClosingParenthesis, acceptsClosingSquareBracketAndCurlyBrace,
                acceptsClosingSquareBracketAndCurlyBrace, acceptsExtraPunctuators, acceptsSemicolons)
        { }
    }
}
