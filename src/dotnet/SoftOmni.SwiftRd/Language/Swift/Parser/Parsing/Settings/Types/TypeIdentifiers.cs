using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public readonly struct TypeIdentifiers(
    bool allowMissingTypeInTerm,
    MaximumElementLimit maximumGenericArgumentsBeforeTypeIdentifierLimit,
    MaximumElementLimit maximumGenericArgumentsBeforePeriodAndAfterTypeIdentifierLimit,
    MaximumElementLimit maximumGenericArgumentsAfterTypeIdentifierLimit,
    MaximumElementLimit maximumConsecutiveTypeIdentifiersLimit,
    bool allowEmptyTerm,
    bool allowLeadingPeriod,
    bool allowTrailingPeriod,
    TypeIdentifiers.LocalWhitespacePolicies whitespacePolicies)
{
    public bool AllowMissingTypeInTerm { get; } = allowMissingTypeInTerm;

    public MaximumElementLimit MaximumGenericArgumentsBeforeTypeIdentifierLimit { get; } = maximumGenericArgumentsBeforeTypeIdentifierLimit;

    public MaximumElementLimit MaximumGenericArgumentsBeforePeriodAndAfterTypeIdentifierLimit { get; } = maximumGenericArgumentsBeforePeriodAndAfterTypeIdentifierLimit;

    public MaximumElementLimit MaximumGenericArgumentsAfterTypeIdentifierLimit { get; } = maximumGenericArgumentsAfterTypeIdentifierLimit;

    public MaximumElementLimit MaximumConsecutiveTypeIdentifiersLimit { get; } = maximumConsecutiveTypeIdentifiersLimit;

    public bool AllowEmptyTerm { get; } = allowEmptyTerm;

    public bool AllowLeadingPeriod { get; } = allowLeadingPeriod;

    public bool AllowTrailingPeriod { get; } = allowTrailingPeriod;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy typeNameToGenericArgumentClausePolicy,
        WhitespacePolicy genericArgumentClauseToTypeNamePolicy,
        WhitespacePolicy typeNameToTypeNamePolicyBeforeGenericArgumentClausePolicy,
        WhitespacePolicy firstTypeNameToLastTypeNamePolicyBeforeGenericArgumentClausePolicy,
        WhitespacePolicy typeNameToTypeNamePolicyAfterGenericArgumentClausePolicy,
        WhitespacePolicy firstTypeNameToLastTypeNamePolicyAfterGenericArgumentClausePolicy,
        WhitespacePolicy periodToTypeNamePolicy,
        WhitespacePolicy periodToGenericArgumentClauseWithFollowupTypeNamePolicy,
        WhitespacePolicy periodToGenericArgumentClauseWithoutFollowupTypeNamePolicy,
        WhitespacePolicy leadingPeriodToTypeNamePolicy,
        WhitespacePolicy leadingPeriodToGenericArgumentClauseWithFollowupTypeNamePolicy,
        WhitespacePolicy leadingPeriodToGenericArgumentClauseWithoutFollowupTypeNamePolicy,
        WhitespacePolicy genericArgumentClauseToPeriodPolicy,
        WhitespacePolicy typeNameToPeriodPolicy,
        WhitespacePolicy periodToPeriodPolicy,
        WhitespacePolicy periodToPeriodOverallPolicy,
        WhitespacePolicy genericArgumentClauseToTrailingPeriodPolicy,
        WhitespacePolicy typeNameToTrailingPeriodPolicy,
        WhitespacePolicy periodToTrailingPeriodPolicy,
        WhitespacePolicy periodToTrailingPeriodOverallPolicy)
    {
        public WhitespacePolicy TypeNameToGenericArgumentClausePolicy { get; } = typeNameToGenericArgumentClausePolicy;

        public WhitespacePolicy GenericArgumentClauseToTypeNamePolicy { get; } = genericArgumentClauseToTypeNamePolicy;

        public WhitespacePolicy TypeNameToTypeNamePolicyBeforeGenericArgumentClausePolicy { get; } = typeNameToTypeNamePolicyBeforeGenericArgumentClausePolicy;

        public WhitespacePolicy FirstTypeNameToLastTypeNamePolicyBeforeGenericArgumentClausePolicy { get; } = firstTypeNameToLastTypeNamePolicyBeforeGenericArgumentClausePolicy;

        public WhitespacePolicy TypeNameToTypeNamePolicyAfterGenericArgumentClausePolicy { get; } = typeNameToTypeNamePolicyAfterGenericArgumentClausePolicy;

        public WhitespacePolicy FirstTypeNameToLastTypeNamePolicyAfterGenericArgumentClausePolicy { get; } = firstTypeNameToLastTypeNamePolicyAfterGenericArgumentClausePolicy;

        public WhitespacePolicy PeriodToTypeNamePolicy { get; } = periodToTypeNamePolicy;

        public WhitespacePolicy PeriodToGenericArgumentClauseWithFollowupTypeNamePolicy { get; } = periodToGenericArgumentClauseWithFollowupTypeNamePolicy;

        public WhitespacePolicy PeriodToGenericArgumentClauseWithoutFollowupTypeNamePolicy { get; } = periodToGenericArgumentClauseWithoutFollowupTypeNamePolicy;

        public WhitespacePolicy LeadingPeriodToTypeNamePolicy { get; } = leadingPeriodToTypeNamePolicy;

        public WhitespacePolicy LeadingPeriodToGenericArgumentClauseWithFollowupTypeNamePolicy { get; } = leadingPeriodToGenericArgumentClauseWithFollowupTypeNamePolicy;

        public WhitespacePolicy LeadingPeriodToGenericArgumentClauseWithoutFollowupTypeNamePolicy { get; } = leadingPeriodToGenericArgumentClauseWithoutFollowupTypeNamePolicy;

        public WhitespacePolicy GenericArgumentClauseToPeriodPolicy { get; } = genericArgumentClauseToPeriodPolicy;

        public WhitespacePolicy TypeNameToPeriodPolicy { get; } = typeNameToPeriodPolicy;

        public WhitespacePolicy PeriodToPeriodPolicy { get; } = periodToPeriodPolicy;

        public WhitespacePolicy PeriodToPeriodOverallPolicy { get; } = periodToPeriodOverallPolicy;

        public WhitespacePolicy GenericArgumentClauseToTrailingPeriodPolicy { get; } = genericArgumentClauseToTrailingPeriodPolicy;

        public WhitespacePolicy TypeNameToTrailingPeriodPolicy { get; } = typeNameToTrailingPeriodPolicy;

        public WhitespacePolicy PeriodToTrailingPeriodPolicy { get; } = periodToTrailingPeriodPolicy;

        public WhitespacePolicy PeriodToTrailingPeriodOverallPolicy { get; } = periodToTrailingPeriodOverallPolicy;
    }
}
