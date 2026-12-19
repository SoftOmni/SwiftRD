using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.CompilerControlStatements.LineControlStatements;

public class LineControlStatement : SwiftCompositeNode, ILineControlStatement
{
    public ReservedSourceLocationKeyword SourceLocationKeyword { get; }
    
    public OpeningParenthesis ArgumentsStart { get; }
    
    public ClosingParenthesis ArgumentsEnd { get; }

    internal LineControlStatement(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children, 
        ReservedSourceLocationKeyword sourceLocationKeyword, OpeningParenthesis argumentsStart, ClosingParenthesis argumentsEnd)
        : base(buffer, children)
    {
        SourceLocationKeyword = sourceLocationKeyword;
        ArgumentsStart = argumentsStart;
        ArgumentsEnd = argumentsEnd;
    }
}
