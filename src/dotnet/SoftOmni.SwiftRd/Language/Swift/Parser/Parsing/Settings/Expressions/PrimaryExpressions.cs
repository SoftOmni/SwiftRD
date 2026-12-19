using System;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct PrimaryExpressions
{
    public PrimaryExpressions(MaximumElementLimit maximumGenericClausesLimit, SelfAndSuperExpressions selfExpressions, SelfAndSuperExpressions superExpressions, IfExpressions ifExpressions, SwitchExpressions switchExpressions, ClosureExpressions closureExpressions, ParenthesizedExpressions parenthesizedExpressions, TupleExpressions tupleExpressions, ImplicitMemberExpressions implicitMemberExpressions, MacroExpansionExpressions macroExpansionExpressions, KeyPathExpressions keyPathExpressions, SelectorExpressions selectorExpressions, KeyPathStringExpressions keyPathStringExpressions, LocalWhitespacePolicies whitespacePolicies)
    {
        string? errorMessage = ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(maximumGenericClausesLimit, "generic clause", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(maximumGenericClausesLimit));
        }
        
        MaximumGenericClausesLimit = maximumGenericClausesLimit;
        SelfExpressions = selfExpressions;
        SuperExpressions = superExpressions;
        IfExpressions = ifExpressions;
        SwitchExpressions = switchExpressions;
        ClosureExpressions = closureExpressions;
        ParenthesizedExpressions = parenthesizedExpressions;
        TupleExpressions = tupleExpressions;
        ImplicitMemberExpressions = implicitMemberExpressions;
        MacroExpansionExpressions = macroExpansionExpressions;
        KeyPathExpressions = keyPathExpressions;
        SelectorExpressions = selectorExpressions;
        KeyPathStringExpressions = keyPathStringExpressions;
        WhitespacePolicies = whitespacePolicies;
    }

    public MaximumElementLimit MaximumGenericClausesLimit { get; }

    public SelfAndSuperExpressions SelfExpressions { get; }
    
    public SelfAndSuperExpressions SuperExpressions { get; }
    
    public IfExpressions IfExpressions { get; }
    
    public SwitchExpressions SwitchExpressions { get; }
    
    public ClosureExpressions ClosureExpressions { get; }
    
    public ParenthesizedExpressions ParenthesizedExpressions { get; }
    
    public TupleExpressions TupleExpressions { get; }

    public ImplicitMemberExpressions ImplicitMemberExpressions { get; }
    
    public MacroExpansionExpressions MacroExpansionExpressions { get; }
    
    public KeyPathExpressions KeyPathExpressions { get; }
    
    public SelectorExpressions SelectorExpressions { get; }
    
    public KeyPathStringExpressions KeyPathStringExpressions { get; }
    
    public LocalWhitespacePolicies WhitespacePolicies { get; }
    
    public readonly struct LocalWhitespacePolicies(WhitespacePolicy identifierToGenericArgumentClauses)
    {
        public WhitespacePolicy IdentifierToGenericArgumentClauses { get; } = identifierToGenericArgumentClauses;
    }
}
