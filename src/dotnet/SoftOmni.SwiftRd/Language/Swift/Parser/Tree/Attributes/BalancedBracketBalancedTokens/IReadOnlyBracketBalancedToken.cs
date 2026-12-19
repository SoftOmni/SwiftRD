using System.Collections.Generic;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes.BalancedBracketBalancedTokens;

public interface IReadOnlyBracketBalancedToken : IReadOnlyBalancedToken,
    IReadOnlyList<IReadOnlyBalancedToken>
{
    IReadOnlyList<IReadOnlyBalancedToken> BalancedTokens { get; }
    
    ISwiftPunctuator? MisplacedActualBalancedTokenEnd { get; }
}
