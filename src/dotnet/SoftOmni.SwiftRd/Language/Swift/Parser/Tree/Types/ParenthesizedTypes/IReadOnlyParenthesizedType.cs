using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.ParenthesizedTypes;

public interface IReadOnlyParenthesizedType : IReadOnlyType
{
    OpeningParenthesis OpeningParenthesis { get; }
    
    IReadOnlyType Type { get; }
    
    ClosingParenthesis ClosingParenthesis { get; }
}
