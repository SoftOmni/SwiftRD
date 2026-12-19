using System;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct AllExpressions
{
    public AllExpressions(MaximumElementLimit maximumConsecutivePrefixOperatorLimit, PostfixExpressions postfixExpressions, Expressions expressions, InOutExpressions inOutExpressions, InfixExpressions infixExpressions, LocalWhitespacePolicies whitespacePolicies)
    {
        string? errorMessage =
            ISwiftParsingSettings.SettingsChecks.CheckMaximumOperatorCount(maximumConsecutivePrefixOperatorLimit,
                "consecutive prefix operator", 1);
        if (errorMessage is not null)
        {
            throw new ArgumentException(errorMessage, nameof(maximumConsecutivePrefixOperatorLimit));
        }
        
        MaximumConsecutivePrefixOperatorLimit = maximumConsecutivePrefixOperatorLimit;
        PostfixExpressions = postfixExpressions;
        Expressions = expressions;
        InOutExpressions = inOutExpressions;
        InfixExpressions = infixExpressions;
        WhitespacePolicies = whitespacePolicies;
    }

    public MaximumElementLimit MaximumConsecutivePrefixOperatorLimit { get; }
    
    public PostfixExpressions PostfixExpressions { get; }
    
    public Expressions Expressions { get; }
    
    public InOutExpressions InOutExpressions { get; }
    
    public InfixExpressions InfixExpressions { get; }

    public LocalWhitespacePolicies WhitespacePolicies { get; }
    
    public readonly struct LocalWhitespacePolicies(
        WhitespacePolicy prefixOperatorToExpressionPolicy,
        WhitespacePolicy prefixOperatorToPrefixOperatorPolicy)
    {
        public WhitespacePolicy PrefixOperatorToExpressionPolicy { get; } = prefixOperatorToExpressionPolicy;

        public WhitespacePolicy PrefixOperatorToPrefixOperatorPolicy { get; } = prefixOperatorToPrefixOperatorPolicy;
    }
}
