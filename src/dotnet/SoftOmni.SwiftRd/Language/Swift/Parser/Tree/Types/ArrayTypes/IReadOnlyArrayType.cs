using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.ArrayTypes;

public interface IReadOnlyArrayType : IReadOnlyType
{
    OpeningSquareBracket OpeningSquareBracket { get; }
    
    IReadOnlyType InnerType { get; }
    
    ClosingSquareBracket ClosingSquareBracket { get; }
    
    int Dimension { get; }
    
    int MinimumDimension { get; }

    void ForInternalUseSetDimension(int dimension);
}
