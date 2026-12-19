using System;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct IfExpressions
{
    public bool AllowEmptyIfBlock { get; }

    public bool AllowEmptyElseIfBlock { get; }

    public bool AllowEmptyElseBlock { get; }

    public ConditionLists ConditionListSettings { get; }

    public bool AllowMissingConditionList { get; }

    public MaximumElementLimit IfBlockStatementLimit { get; }

    public MaximumElementLimit ElseIfBlockStatementLimit { get; }

    public MaximumElementLimit MaximumElseIfBlocksLimit { get; }

    public MaximumElementLimit ElseBlockStatementLimit { get; }

    public bool AllowDanglingElseIfBlocks { get; }

    public bool AllowDanglingElseBlocks { get; }

    public bool AllowBlocklessIfBlockSingleStatement { get; }

    public bool AllowBlocklessIfBlockStatements { get; }

    public bool AllowBlocklessElseIfBlockSingleStatement { get; }

    public bool AllowBlocklessElseIfBlockStatements { get; }

    public bool AllowBlocklessElseBlockSingleStatement { get; }

    public bool AllowBlocklessElseBlockStatements { get; }

    public BracePolicy IfBlockPolicy { get; }

    public BracePolicy ElseIfBlockPolicy { get; }

    public BracePolicy ElseBlockPolicy { get; }

    public MaximumElementLimit MaximumUnterminatedBlockStatements { get; }

    public LocalWhitespacePolicies WhitespacePolicies { get; }

    public IfExpressions(bool allowEmptyIfBlock, bool allowEmptyElseIfBlock, bool allowEmptyElseBlock,
        bool allowMissingConditionList,
        ConditionLists conditionListSettings,
        MaximumElementLimit maximumUnterminatedBlockStatements, MaximumElementLimit maximumElseIfBlocksLimit,
        MaximumElementLimit ifBlockStatementLimit, MaximumElementLimit elseIfBlockStatementLimit,
        MaximumElementLimit elseBlockStatementLimit, bool allowDanglingElseIfBlocks, bool allowDanglingElseBlocks,
        bool allowBlocklessIfBlockSingleStatement, bool allowBlocklessIfBlockStatements,
        bool allowBlocklessElseIfBlockSingleStatement, bool allowBlocklessElseIfBlockStatements,
        bool allowBlocklessElseBlockSingleStatement, bool allowBlocklessElseBlockStatements, BracePolicy ifBlockPolicy,
        BracePolicy elseIfBlockPolicy, BracePolicy elseBlockPolicy, LocalWhitespacePolicies whitespacePolicies)
    {
        string? errorMessage = ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(ifBlockStatementLimit, "if block statement", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(ifBlockStatementLimit));
        }

        errorMessage = ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(elseIfBlockStatementLimit, "else-if block statement", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(elseIfBlockStatementLimit));
        }

        errorMessage = ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(elseBlockStatementLimit, "else block statement", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(elseBlockStatementLimit));
        }

        AllowEmptyIfBlock = allowEmptyIfBlock;
        AllowEmptyElseIfBlock = allowEmptyElseIfBlock;
        AllowEmptyElseBlock = allowEmptyElseBlock;
        AllowMissingConditionList = allowMissingConditionList;
        ConditionListSettings = conditionListSettings;
        MaximumElseIfBlocksLimit = maximumElseIfBlocksLimit;
        IfBlockStatementLimit = ifBlockStatementLimit;
        ElseIfBlockStatementLimit = elseIfBlockStatementLimit;
        ElseBlockStatementLimit = elseBlockStatementLimit;
        MaximumUnterminatedBlockStatements = maximumUnterminatedBlockStatements;
        WhitespacePolicies = whitespacePolicies;
        AllowDanglingElseIfBlocks = allowDanglingElseIfBlocks;
        AllowDanglingElseBlocks = allowDanglingElseBlocks;
        AllowBlocklessIfBlockSingleStatement = allowBlocklessIfBlockSingleStatement;
        AllowBlocklessIfBlockStatements = allowBlocklessIfBlockStatements;
        AllowBlocklessElseIfBlockSingleStatement = allowBlocklessElseIfBlockSingleStatement;
        AllowBlocklessElseIfBlockStatements = allowBlocklessElseIfBlockStatements;
        AllowBlocklessElseBlockSingleStatement = allowBlocklessElseBlockSingleStatement;
        AllowBlocklessElseBlockStatements = allowBlocklessElseBlockStatements;
        IfBlockPolicy = ifBlockPolicy;
        ElseIfBlockPolicy = elseIfBlockPolicy;
        ElseBlockPolicy = elseBlockPolicy;
    }

    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy ifToConditionPolicy,
        WhitespacePolicy ifToStatementPolicy,
        WhitespacePolicy conditionToElseIfPolicy,
        WhitespacePolicy statementToElseIfPolicy,
        WhitespacePolicy ifToElseIfPolicy,
        WhitespacePolicy ifToElseIfOverallPolicy,
        WhitespacePolicy ifToElsePolicy,
        WhitespacePolicy ifToElseOverallPolicy,
        WhitespacePolicy elseIfToConditionPolicy,
        WhitespacePolicy elseIfToStatementPolicy,
        WhitespacePolicy conditionToElseIfElementPolicy,
        WhitespacePolicy statementToElseIfElementPolicy,
        WhitespacePolicy elseIfToElsePolicy,
        WhitespacePolicy conditionToElsePolicy,
        WhitespacePolicy statementToElsePolicy,
        WhitespacePolicy elseToConditionPolicy,
        WhitespacePolicy statementToConditionPolicy,
        WhitespacePolicy identifierLeftPolicy,
        WhitespacePolicy identifierRightPolicy)
    {
        public WhitespacePolicy IfToConditionPolicy { get; } = ifToConditionPolicy;

        public WhitespacePolicy IfToStatementPolicy { get; } = ifToStatementPolicy;

        public WhitespacePolicy ConditionToElseIfPolicy { get; } = conditionToElseIfPolicy;

        public WhitespacePolicy StatementToElseIfPolicy { get; } = statementToElseIfPolicy;

        public WhitespacePolicy IfToElseIfPolicy { get; } = ifToElseIfPolicy;

        public WhitespacePolicy IfToElseIfOverallPolicy { get; } = ifToElseIfOverallPolicy;

        public WhitespacePolicy IfToElsePolicy { get; } = ifToElsePolicy;

        public WhitespacePolicy IfToElseOverallPolicy { get; } = ifToElseOverallPolicy;

        public WhitespacePolicy ElseIfToConditionPolicy { get; } = elseIfToConditionPolicy;

        public WhitespacePolicy ElseIfToStatementPolicy { get; } = elseIfToStatementPolicy;

        public WhitespacePolicy ConditionToElseIfElementPolicy { get; } = conditionToElseIfElementPolicy;

        public WhitespacePolicy StatementToElseIfElementPolicy { get; } = statementToElseIfElementPolicy;

        public WhitespacePolicy ElseIfToElsePolicy { get; } = elseIfToElsePolicy;

        public WhitespacePolicy ConditionToElsePolicy { get; } = conditionToElsePolicy;

        public WhitespacePolicy StatementToElsePolicy { get; } = statementToElsePolicy;

        public WhitespacePolicy ElseToConditionPolicy { get; } = elseToConditionPolicy;

        public WhitespacePolicy StatementToConditionPolicy { get; } = statementToConditionPolicy;

        public WhitespacePolicy IdentifierLeftPolicy { get; } = identifierLeftPolicy;

        public WhitespacePolicy IdentifierRightPolicy { get; } = identifierRightPolicy;
    }
}
