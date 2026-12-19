using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes.BalancedBracketBalancedTokens;

public interface IReadOnlyParenthesisBracketBalancedToken
    : IReadOnlyBracketBalancedToken
{
    OpeningParenthesis BalancedTokensStart { get; }

    ClosingParenthesis? BalancedTokenEnd { get; }
}
