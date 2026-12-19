using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Variables.GetterSetterBlocks.KeywordBlocks.Clauses;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.Variables.GetterSetterBlocks.RegularBlocks;

public interface IReadOnlyDiscreteGetterSetterGetterSetterKeywordBlock : IReadOnlyGetterSetterBlock
{
    OpeningCurlyBrace GetterSetterClauseStart { get; }
    
    IReadOnlyGetterKeywordClause GetterClause { get; }
    
    IReadOnlySetterKeywordClause? SetterClause { get; }
    
    ClosingCurlyBrace GetterSetterClauseEnd { get; }

    bool IsGetterFirst();

    bool IsSetterFirst();

    bool CanSwapPositions();
}
