using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.DictionaryTypes;

public interface IReadOnlyDictionaryType : IReadOnlyType
{
    OpeningSquareBracket OpeningSquareBracket { get; }
    
    IReadOnlyType KeyType { get; }
    
    Colon Colon { get; }
    
    IReadOnlyType ValueType { get; }
    
    ClosingSquareBracket ClosingSquareBracket { get; }
}
