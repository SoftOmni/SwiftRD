using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.FunctionTypes.ThrowClauses;

public interface IReadOnlySpecificTypeThrowsClause : IReadOnlyThrowsClause
{
    OpeningParenthesis OpeningParenthesis { get; }
    
    IReadOnlyType ErrorType { get; }
    
    ClosingParenthesis ClosingParenthesis { get; }
}
