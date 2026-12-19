using System.Collections.Generic;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.InternalNode;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.PrimaryExpressions.ClosureExpressions.CaptureLists;

public interface IReadOnlyCaptureList : ISwiftInternalNode<SwiftCompositeNode>, IReadOnlyList<IReadOnlyCaptureListItem>
{
    OpeningSquareBracket OpeningSquareBracket { get; }
    
    IReadOnlyList<IReadOnlyCaptureListItem> Items { get; }
    
    IReadOnlyList<Comma> Commas { get; }
    
    ClosingSquareBracket ClosingSquareBracket { get; }
    
    new IReadOnlyCaptureListItem this[int index] { get; }
}
// TODO: Finish closures