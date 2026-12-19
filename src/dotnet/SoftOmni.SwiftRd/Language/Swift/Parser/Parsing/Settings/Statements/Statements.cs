using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Statements;

public readonly struct Statements(
    AllExpressions allExpressions,
    Declarations.Declarations declarations,
    ForInStatements forInStatements,
    WhileStatements whileStatements,
    RepeatWhileStatements repeatWhileStatements,
    IfStatements ifStatements,
    GuardStatements guardStatements,
    SwitchExpressions switchExpressions,
    LabeledStatements labeledStatements,
    BreakStatements breakStatements,
    ContinueStatements continueStatements,
    FallthroughStatements fallthroughStatements,
    ReturnStatements returnStatements,
    ThrowStatements throwStatements,
    DeferStatements deferStatements,
    DoStatements doStatements,
    ConditionalCompilationBlocks conditionalCompilationBlocks,
    LineControlStatements lineControlStatements,
    CompileTimeDiagnosticStatement diagnosticStatements,
    Statements.LocalWhitespacePolicies whitespacePolicies)
{
    public AllExpressions AllExpressions { get; } = allExpressions;

    public Declarations.Declarations Declarations { get; } = declarations;

    public ForInStatements ForInStatements { get; } = forInStatements;

    public WhileStatements WhileStatements { get; } = whileStatements;

    public RepeatWhileStatements RepeatWhileStatements { get; } = repeatWhileStatements;

    public IfStatements IfStatements { get; } = ifStatements;

    public GuardStatements GuardStatements { get; } = guardStatements;

    public SwitchExpressions SwitchExpressions { get; } = switchExpressions;

    public LabeledStatements LabeledStatements { get; } = labeledStatements;

    public BreakStatements BreakStatements { get; } = breakStatements;

    public ContinueStatements ContinueStatements { get; } = continueStatements;

    public FallthroughStatements FallthroughStatements { get; } = fallthroughStatements;

    public ReturnStatements ReturnStatements { get; } = returnStatements;

    public ThrowStatements ThrowStatements { get; } = throwStatements;

    public DeferStatements DeferStatements { get; } = deferStatements;

    public DoStatements DoStatements { get; } = doStatements;

    public ConditionalCompilationBlocks ConditionalCompilationBlocks { get; } = conditionalCompilationBlocks;

    public LineControlStatements LineControlStatements { get; } = lineControlStatements;

    public CompileTimeDiagnosticStatement DiagnosticStatements { get; } = diagnosticStatements;

    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;

    public readonly struct LocalWhitespacePolicies(WhitespacePolicy statementToStatementPolicy)
    {
        public WhitespacePolicy StatementToStatementPolicy { get; } = statementToStatementPolicy;
    }

}
