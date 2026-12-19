using System.Collections.Generic;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.Literals.ComposedLiterals.ArrayLiterals;

public interface IReadOnlyArrayLiteral : IReadOnlyLiteral<IReadOnlyExpression[]>, IReadOnlyList<IReadOnlyExpression>
{
    OpeningSquareBracket OpeningSquareBracket { get; }
    
    IReadOnlyList<IReadOnlyExpression> Expressions { get; }
    
    IReadOnlyList<Comma> Commas { get; }
    
    ClosingSquareBracket ClosingSquareBracket { get; }
}