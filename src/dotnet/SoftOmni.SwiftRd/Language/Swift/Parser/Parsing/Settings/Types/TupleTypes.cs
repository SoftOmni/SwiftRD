using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public readonly struct TupleTypes(
    BracePolicy tupleParenthesizesPolicies,
    bool allowLeadingComma,
    bool allowTrailingComma,
    bool allowEmptyTerm,
    bool allowMissingElementName,
    bool allowMissingTypeDeclaration,
    bool allowCSharpTupleElementDeclaration,
    TupleTypes.LocalWhitespacePolicies whitespacePolicies)
{
    public BracePolicy TupleParenthesizesPolicies { get; } = tupleParenthesizesPolicies;

    public bool AllowLeadingComma { get; } = allowLeadingComma;

    public bool AllowTrailingComma { get; } = allowTrailingComma;

    public bool AllowEmptyTerm { get; } = allowEmptyTerm;

    public bool AllowMissingElementName { get; } = allowMissingElementName;

    public bool AllowMissingTypeDeclaration { get; } = allowMissingTypeDeclaration;

    public bool AllowCSharpTupleElementDeclaration { get; } = allowCSharpTupleElementDeclaration;
    
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy braceToBracePolicy,
        WhitespacePolicy termSeparatorToTermSeparatorDirectPolicy,
        WhitespacePolicy termSeparatorToTermSeparatorOverallPolicy,
        WhitespacePolicy identifierToIdentifierDirectPolicy,
        WhitespacePolicy identifierToColonPolicy,
        WhitespacePolicy identifierToTypeDirectPolicy,
        WhitespacePolicy identifierToTypeOverallPolicy,
        WhitespacePolicy typeToTypePolicy)
    {
        public WhitespacePolicy BraceToBracePolicy { get; } = braceToBracePolicy;

        public WhitespacePolicy TermSeparatorToTermSeparatorDirectPolicy { get; } = termSeparatorToTermSeparatorDirectPolicy;

        public WhitespacePolicy TermSeparatorToTermSeparatorOverallPolicy { get; } = termSeparatorToTermSeparatorOverallPolicy;

        public WhitespacePolicy IdentifierToIdentifierDirectPolicy { get; } = identifierToIdentifierDirectPolicy;

        public WhitespacePolicy IdentifierToColonPolicy { get; } = identifierToColonPolicy;

        public WhitespacePolicy IdentifierToTypeDirectPolicy { get; } = identifierToTypeDirectPolicy;

        public WhitespacePolicy IdentifierToTypeOverallPolicy { get; } = identifierToTypeOverallPolicy;

        public WhitespacePolicy TypeToTypePolicy { get; } = typeToTypePolicy;
    }
}
