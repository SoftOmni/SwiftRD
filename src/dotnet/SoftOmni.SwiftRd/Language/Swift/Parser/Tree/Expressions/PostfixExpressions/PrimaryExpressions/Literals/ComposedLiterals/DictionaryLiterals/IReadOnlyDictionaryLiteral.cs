using System.Collections.Generic;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.Literals.ComposedLiterals.DictionaryLiterals;

public interface IReadOnlyDictionaryLiteral : IReadOnlyLiteral<IDictionary<IReadOnlyExpression, IReadOnlyExpression>>, IReadOnlyList<IReadOnlyDictionaryLiteralElement>
{
    OpeningSquareBracket OpeningSquareBracket { get; }
    
    IReadOnlyList<IReadOnlyDictionaryLiteralElement> DictionaryLiteralElements { get; }
    
    IReadOnlyList<Comma> Commas { get; }
    
    ClosingSquareBracket ClosingSquareBracket { get; }
}
