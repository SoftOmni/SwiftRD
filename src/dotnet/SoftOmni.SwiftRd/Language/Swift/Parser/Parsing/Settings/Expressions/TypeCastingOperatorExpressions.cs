using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct TypeCastingOperatorExpressions(
    MaximumElementLimit questionMarksAfterIsImmediately,
    MaximumElementLimit exclamationMarksAfterIsImmediately,
    MaximumElementLimit questionMarksAfterAsImmediately,
    MaximumElementLimit exclamationMarksAfterAsImmediately,
    TypeCastingOperatorExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public MaximumElementLimit QuestionMarksAfterIsImmediately { get; } = questionMarksAfterIsImmediately;

    public MaximumElementLimit ExclamationMarksAfterIsImmediately { get; } = exclamationMarksAfterIsImmediately;

    public MaximumElementLimit QuestionMarksAfterAsImmediately { get; } = questionMarksAfterAsImmediately;

    public MaximumElementLimit ExclamationMarksAfterAsImmediately { get; } = exclamationMarksAfterAsImmediately;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy isToTypePolicy,
        WhitespacePolicy isToTypeOverallPolicy,
        WhitespacePolicy asToTypePolicy,
        WhitespacePolicy asToTypeOverallPolicy,
        WhitespacePolicy isToQuestionMarkPolicy,
        WhitespacePolicy isToExclamationMarkPolicy,
        WhitespacePolicy asToQuestionMarkPolicy,
        WhitespacePolicy asToExclamationMarkPolicy,
        WhitespacePolicy isQuestionMarkToQuestionMarkPolicy,
        WhitespacePolicy isQuestionMarkToQuestionMarkOverallPolicy,
        WhitespacePolicy isExclamationMarkToExclamationMarkPolicy,
        WhitespacePolicy isExclamationMarkToExclamationMarkOverallPolicy,
        WhitespacePolicy asQuestionMarkToQuestionMarkPolicy,
        WhitespacePolicy asQuestionMarkToQuestionMarkOverallPolicy,
        WhitespacePolicy asExclamationMarkToExclamationMarkPolicy,
        WhitespacePolicy asExclamationMarkToExclamationMarkOverallPolicy,
        WhitespacePolicy isQuestionMarkToTypePolicy,
        WhitespacePolicy isExclamationMarkToTypePolicy,
        WhitespacePolicy asQuestionMarkToTypePolicy,
        WhitespacePolicy asExclamationMarkToTypePolicy)
    {
        public WhitespacePolicy IsToTypePolicy { get; } = isToTypePolicy;

        public WhitespacePolicy IsToTypeOverallPolicy { get; } = isToTypeOverallPolicy;

        public WhitespacePolicy AsToTypePolicy { get; } = asToTypePolicy;

        public WhitespacePolicy AsToTypeOverallPolicy { get; } = asToTypeOverallPolicy;

        public WhitespacePolicy IsToQuestionMarkPolicy { get; } = isToQuestionMarkPolicy;

        public WhitespacePolicy IsToExclamationMarkPolicy { get; } = isToExclamationMarkPolicy;

        public WhitespacePolicy AsToQuestionMarkPolicy { get; } = asToQuestionMarkPolicy;

        public WhitespacePolicy AsToExclamationMarkPolicy { get; } = asToExclamationMarkPolicy;

        public WhitespacePolicy IsQuestionMarkToQuestionMarkPolicy { get; } = isQuestionMarkToQuestionMarkPolicy;

        public WhitespacePolicy IsQuestionMarkToQuestionMarkOverallPolicy { get; } = isQuestionMarkToQuestionMarkOverallPolicy;

        public WhitespacePolicy IsExclamationMarkToExclamationMarkPolicy { get; } = isExclamationMarkToExclamationMarkPolicy;

        public WhitespacePolicy IsExclamationMarkToExclamationMarkOverallPolicy { get; } = isExclamationMarkToExclamationMarkOverallPolicy;

        public WhitespacePolicy AsQuestionMarkToQuestionMarkPolicy { get; } = asQuestionMarkToQuestionMarkPolicy;

        public WhitespacePolicy AsQuestionMarkToQuestionMarkOverallPolicy { get; } = asQuestionMarkToQuestionMarkOverallPolicy;

        public WhitespacePolicy AsExclamationMarkToExclamationMarkPolicy { get; } = asExclamationMarkToExclamationMarkPolicy;

        public WhitespacePolicy AsExclamationMarkToExclamationMarkOverallPolicy { get; } = asExclamationMarkToExclamationMarkOverallPolicy;

        public WhitespacePolicy IsQuestionMarkToTypePolicy { get; } = isQuestionMarkToTypePolicy;

        public WhitespacePolicy IsExclamationMarkToTypePolicy { get; } = isExclamationMarkToTypePolicy;

        public WhitespacePolicy AsQuestionMarkToTypePolicy { get; } = asQuestionMarkToTypePolicy;

        public WhitespacePolicy AsExclamationMarkToTypePolicy { get; } = asExclamationMarkToTypePolicy;
    }
}
