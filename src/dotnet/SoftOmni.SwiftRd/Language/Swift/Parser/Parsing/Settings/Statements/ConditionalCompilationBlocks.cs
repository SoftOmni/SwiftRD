using System;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct ConditionalCompilationBlocks
{
    public GeneralStatementSettings GeneralStatementSettings { get; }
    
    public bool ConsiderUnknownOperatingSystemAsValid { get; }

    public bool ConsiderUnknownArchitectureAsValid { get; }

    public bool ConsiderUnknownEnvironmentAsValid { get; }

    public bool ConsiderSingleAmpersandWhenOperatorImpossibleDoubleAmpersand { get; }

    public bool ConsiderSingleVerticalSlashWhenOperatorImpossibleDoubleVerticalSlash { get; }

    public MaximumElementLimit MaximumAmpersandInOperatorLimit { get; }

    public MaximumElementLimit MaximumVerticalSlashInOperatorLimit { get; }

    public bool AllowMatchingUpInScopesUnlessExplicitRulesOverride { get; }

    public bool AllowMatchingDownInScopesUnlessExplicitRulesOverride { get; }

    public IntrinsicFunctionCalls FunctionsSettings { get; }

    public bool NonConformantArgumentsCauseStop { get; }

    public bool NonConformantArgumentFormsCauseStop { get; }

    public bool NonConformantArgumentValuesCauseStop { get; }

    public bool AllowTrailingVersionFieldPeriod { get; }

    public bool AllowLeadingTrailingVersionFieldPeriod { get; }

    public bool AllowEmptyIfBlock { get; }

    public bool AllowEmptyElseIfBlock { get; }

    public bool AllowEmptyElseBlock { get; }

    public MaximumElementLimit MaximumUnterminatedBlockStatements { get; }

    public LocalWhitespacePolicies WhitespacePolicies { get; }

    // TODO: From expressions, add operator settings
    public ConditionalCompilationBlocks(GeneralStatementSettings generalStatementSettings,
        bool considerUnknownOperatingSystemAsValid, bool considerUnknownArchitectureAsValid,
        bool considerUnknownEnvironmentAsValid, bool considerSingleAmpersandWhenOperatorImpossibleDoubleAmpersand,
        bool considerSingleVerticalSlashWhenOperatorImpossibleDoubleVerticalSlash, MaximumElementLimit maximumAmpersandInOperatorLimit,
        MaximumElementLimit maximumVerticalSlashInOperatorLimit, bool allowMatchingUpInScopesUnlessExplicitRulesOverride,
        bool allowMatchingDownInScopesUnlessExplicitRulesOverride, IntrinsicFunctionCalls functionsSettings, bool nonConformantArgumentsCauseStop,
        bool nonConformantArgumentFormsCauseStop, bool nonConformantArgumentValuesCauseStop, bool allowTrailingVersionFieldPeriod,
        bool allowLeadingTrailingVersionFieldPeriod, bool allowEmptyIfBlock, bool allowEmptyElseIfBlock, bool allowEmptyElseBlock,
        MaximumElementLimit maximumUnterminatedBlockStatements, LocalWhitespacePolicies whitespacePolicies
    )
    {
        string? errorMessage = ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(maximumAmpersandInOperatorLimit, "ampersand", 2);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(maximumAmpersandInOperatorLimit));
        }

        errorMessage = ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(maximumVerticalSlashInOperatorLimit, "vertical slash", 2);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(maximumVerticalSlashInOperatorLimit));
        }

        GeneralStatementSettings = generalStatementSettings;
        ConsiderUnknownOperatingSystemAsValid = considerUnknownOperatingSystemAsValid;
        ConsiderUnknownArchitectureAsValid = considerUnknownArchitectureAsValid;
        ConsiderUnknownEnvironmentAsValid = considerUnknownEnvironmentAsValid;
        ConsiderSingleAmpersandWhenOperatorImpossibleDoubleAmpersand = considerSingleAmpersandWhenOperatorImpossibleDoubleAmpersand;
        ConsiderSingleVerticalSlashWhenOperatorImpossibleDoubleVerticalSlash = considerSingleVerticalSlashWhenOperatorImpossibleDoubleVerticalSlash;
        MaximumAmpersandInOperatorLimit = maximumAmpersandInOperatorLimit;
        MaximumVerticalSlashInOperatorLimit = maximumVerticalSlashInOperatorLimit;
        AllowMatchingUpInScopesUnlessExplicitRulesOverride = allowMatchingUpInScopesUnlessExplicitRulesOverride;
        AllowMatchingDownInScopesUnlessExplicitRulesOverride = allowMatchingDownInScopesUnlessExplicitRulesOverride;
        FunctionsSettings = functionsSettings;
        NonConformantArgumentsCauseStop = nonConformantArgumentsCauseStop;
        NonConformantArgumentFormsCauseStop = nonConformantArgumentFormsCauseStop;
        NonConformantArgumentValuesCauseStop = nonConformantArgumentValuesCauseStop;
        AllowTrailingVersionFieldPeriod = allowTrailingVersionFieldPeriod;
        AllowLeadingTrailingVersionFieldPeriod = allowLeadingTrailingVersionFieldPeriod;
        AllowEmptyIfBlock = allowEmptyIfBlock;
        AllowEmptyElseIfBlock = allowEmptyElseIfBlock;
        AllowEmptyElseBlock = allowEmptyElseBlock;
        MaximumUnterminatedBlockStatements = maximumUnterminatedBlockStatements;
        WhitespacePolicies = whitespacePolicies;
    }

    public readonly struct LocalWhitespacePolicies(
        FunctionCalls.LocalWhitespacePolicies functionWhitespacePolicies,
        WhitespacePolicy ifToConditionPolicy,
        WhitespacePolicy ifToStatementPolicy,
        WhitespacePolicy conditionToElseIfPolicy,
        WhitespacePolicy statementToElseIfPolicy,
        WhitespacePolicy ifToElseIfPolicy,
        WhitespacePolicy ifToElseIfOverallPolicy,
        WhitespacePolicy ifToElsePolicy,
        WhitespacePolicy ifToElseOverallPolicy,
        WhitespacePolicy ifToEndIfPolicy,
        WhitespacePolicy ifToEndIfOverallPolicy,
        WhitespacePolicy elseIfToConditionPolicy,
        WhitespacePolicy elseIfToStatementPolicy,
        WhitespacePolicy conditionToElseIfElementPolicy,
        WhitespacePolicy statementToElseIfElementPolicy,
        WhitespacePolicy elseIfToElsePolicy,
        WhitespacePolicy elseIfToEndPolicy,
        WhitespacePolicy conditionToElsePolicy,
        WhitespacePolicy statementToElsePolicy,
        WhitespacePolicy elseToConditionPolicy,
        WhitespacePolicy statementToConditionPolicy,
        WhitespacePolicy elseToEndPolicy,
        WhitespacePolicy elseToEndOverallPolicy,
        WhitespacePolicy identifierLeftPolicy,
        WhitespacePolicy identifierRightPolicy)
    {
        public FunctionCalls.LocalWhitespacePolicies FunctionWhitespacePolicies { get; } = functionWhitespacePolicies;

        public WhitespacePolicy IfToConditionPolicy { get; } = ifToConditionPolicy;

        public WhitespacePolicy IfToStatementPolicy { get; } = ifToStatementPolicy;

        public WhitespacePolicy ConditionToElseIfPolicy { get; } = conditionToElseIfPolicy;

        public WhitespacePolicy StatementToElseIfPolicy { get; } = statementToElseIfPolicy;

        public WhitespacePolicy IfToElseIfPolicy { get; } = ifToElseIfPolicy;

        public WhitespacePolicy IfToElseIfOverallPolicy { get; } = ifToElseIfOverallPolicy;

        public WhitespacePolicy IfToElsePolicy { get; } = ifToElsePolicy;

        public WhitespacePolicy IfToElseOverallPolicy { get; } = ifToElseOverallPolicy;

        public WhitespacePolicy IfToEndIfPolicy { get; } = ifToEndIfPolicy;

        public WhitespacePolicy IfToEndIfOverallPolicy { get; } = ifToEndIfOverallPolicy;

        public WhitespacePolicy ElseIfToConditionPolicy { get; } = elseIfToConditionPolicy;

        public WhitespacePolicy ElseIfToStatementPolicy { get; } = elseIfToStatementPolicy;

        public WhitespacePolicy ConditionToElseIfElementPolicy { get; } = conditionToElseIfElementPolicy;

        public WhitespacePolicy StatementToElseIfElementPolicy { get; } = statementToElseIfElementPolicy;

        public WhitespacePolicy ElseIfToElsePolicy { get; } = elseIfToElsePolicy;

        public WhitespacePolicy ElseIfToEndPolicy { get; } = elseIfToEndPolicy;

        public WhitespacePolicy ConditionToElsePolicy { get; } = conditionToElsePolicy;

        public WhitespacePolicy StatementToElsePolicy { get; } = statementToElsePolicy;

        public WhitespacePolicy ElseToConditionPolicy { get; } = elseToConditionPolicy;

        public WhitespacePolicy StatementToConditionPolicy { get; } = statementToConditionPolicy;

        public WhitespacePolicy ElseToEndPolicy { get; } = elseToEndPolicy;

        public WhitespacePolicy ElseToEndOverallPolicy { get; } = elseToEndOverallPolicy;

        public WhitespacePolicy IdentifierLeftPolicy { get; } = identifierLeftPolicy;

        public WhitespacePolicy IdentifierRightPolicy { get; } = identifierRightPolicy;
    }
}
