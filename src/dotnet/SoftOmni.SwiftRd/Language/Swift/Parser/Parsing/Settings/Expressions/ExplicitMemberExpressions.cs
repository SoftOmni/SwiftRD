using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct ExplicitMemberExpressions(
    bool allowGenericBeforeArguments,
    MaximumElementLimit maximumConsecutiveColonLimit,
    bool allowMissingArgumentName,
    BracePolicy argumentsBracePolicies,
    bool allowDanglingMemberCall,
    bool allowMissingMainMember,
    ConditionalCompilationBlocks conditionalCompilationBlocks,
    ExplicitMemberExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public bool AllowMissingMainMember { get; } = allowMissingMainMember;

    public bool AllowDanglingMemberCall { get; } = allowDanglingMemberCall;

    public BracePolicy ArgumentsBracePolicies { get; } = argumentsBracePolicies;

    public bool AllowMissingArgumentName { get; } = allowMissingArgumentName;

    public MaximumElementLimit MaximumConsecutiveColonLimit { get; } = maximumConsecutiveColonLimit;

    public bool AllowGenericBeforeArguments { get; } = allowGenericBeforeArguments;

    public ConditionalCompilationBlocks ConditionalCompilationBlocks { get; } = conditionalCompilationBlocks;
    
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy argumentToColonPolicy,
        WhitespacePolicy colonToArgumentPolicy,
        WhitespacePolicy argumentToArgumentDirectPolicy,
        WhitespacePolicy argumentToArgumentOverallPolicy,
        WhitespacePolicy colonToColonDirectPolicy,
        WhitespacePolicy colonToColonOverallPolicy,
        WhitespacePolicy periodToDecimalPolicy,
        WhitespacePolicy periodToIdentifierPolicy,
        WhitespacePolicy periodToGenericPolicy,
        WhitespacePolicy periodToConditionalCompilationBlocksPolicy,
        WhitespacePolicy expressionToPeriodPolicy,
        WhitespacePolicy expressionToFollowupImmediatePolicy,
        WhitespacePolicy expressionToFollowupOverallPolicy,
        WhitespacePolicy genericToArgumentsPolicy,
        WhitespacePolicy periodToArgumentsDirectPolicy,
        WhitespacePolicy periodToArgumentsOverallPolicy)
    {
        public WhitespacePolicy ArgumentToColonPolicy { get; } = argumentToColonPolicy;

        public WhitespacePolicy ColonToArgumentPolicy { get; } = colonToArgumentPolicy;

        public WhitespacePolicy ArgumentToArgumentDirectPolicy { get; } = argumentToArgumentDirectPolicy;

        public WhitespacePolicy ArgumentToArgumentOverallPolicy { get; } = argumentToArgumentOverallPolicy;

        public WhitespacePolicy ColonToColonDirectPolicy { get; } = colonToColonDirectPolicy;

        public WhitespacePolicy ColonToColonOverallPolicy { get; } = colonToColonOverallPolicy;

        public WhitespacePolicy PeriodToDecimalPolicy { get; } = periodToDecimalPolicy;

        public WhitespacePolicy PeriodToIdentifierPolicy { get; } = periodToIdentifierPolicy;

        public WhitespacePolicy PeriodToGenericPolicy { get; } = periodToGenericPolicy;

        public WhitespacePolicy PeriodToConditionalCompilationBlocksPolicy { get; } = periodToConditionalCompilationBlocksPolicy;

        public WhitespacePolicy ExpressionToPeriodPolicy { get; } = expressionToPeriodPolicy;

        public WhitespacePolicy ExpressionToFollowupImmediatePolicy { get; } = expressionToFollowupImmediatePolicy;

        public WhitespacePolicy ExpressionToFollowupOverallPolicy { get; } = expressionToFollowupOverallPolicy;

        public WhitespacePolicy GenericToArgumentsPolicy { get; } = genericToArgumentsPolicy;

        public WhitespacePolicy PeriodToArgumentsDirectPolicy { get; } = periodToArgumentsDirectPolicy;

        public WhitespacePolicy PeriodToArgumentsOverallPolicy { get; } = periodToArgumentsOverallPolicy;
    }
}
