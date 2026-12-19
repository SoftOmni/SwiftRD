using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Expressions.PostfixExpressions.FunctionCallExpressions.Arguments;

public class FunctionCallArgumentList : SwiftCompositeNode, IFunctionCallArgumentList
{
    public OpeningParenthesis OpeningParenthesis { get; }

    private readonly List<IFunctionCallArgument> _arguments;

    private readonly List<Comma> _commas;
    
    public ClosingParenthesis ClosingParenthesis { get; }

    internal FunctionCallArgumentList(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        OpeningParenthesis openingParenthesis, List<IFunctionCallArgument> arguments,
        List<Comma> commas, ClosingParenthesis closingParenthesis)
        : base(buffer, children)
    {
        OpeningParenthesis = openingParenthesis;
        _arguments = arguments;
        _commas = commas;
        ClosingParenthesis = closingParenthesis;
    }

    public IReadOnlyList<IFunctionCallArgument> Arguments => _arguments;

    IReadOnlyList<IReadOnlyFunctionCallArgument> IReadOnlyFunctionCallArgumentList.Arguments => Arguments;

    public IReadOnlyList<Comma> Commas => _commas;

    public int Count => _arguments.Count;

    public bool IsReadOnly => false;

    public new IFunctionCallArgument this[int index]
    {
        get => _arguments[index];
        set => throw new NotImplementedException();
    }

    IReadOnlyFunctionCallArgument IReadOnlyFunctionCallArgumentList.this[int index] => _arguments[index];

    IReadOnlyFunctionCallArgument IReadOnlyList<IReadOnlyFunctionCallArgument>.this[int index] => _arguments[index];

    IEnumerator IEnumerable.GetEnumerator()
    {
        return _arguments.GetEnumerator();
    }

    IEnumerator<IReadOnlyFunctionCallArgument> IEnumerable<IReadOnlyFunctionCallArgument>.GetEnumerator()
    {
        return _arguments.GetEnumerator();
    }

    IEnumerator<IReadOnlyFunctionCallArgument> IReadOnlyFunctionCallArgumentList.GetEnumerator()
    {
        return _arguments.GetEnumerator();
    }

    IEnumerator<IFunctionCallArgument> IEnumerable<IFunctionCallArgument>.GetEnumerator()
    {
        return _arguments.GetEnumerator();
    }

    IEnumerator<IFunctionCallArgument> IFunctionCallArgumentList.GetEnumerator()
    {
        return _arguments.GetEnumerator();
    }

    public bool Contains(IFunctionCallArgument item)
    {
        return _arguments.Contains(item);
    }

    public int IndexOf(IFunctionCallArgument item)
    {
        return _arguments.IndexOf(item);
    }

    public void CopyTo(IFunctionCallArgument[] array, int arrayIndex)
    {
        _arguments.CopyTo(array, arrayIndex);
    }

    public void Add(IFunctionCallArgument item)
    {
        throw new NotImplementedException();
    }

    public void Clear()
    {
        throw new NotImplementedException();
    }

    public bool Remove(IFunctionCallArgument item)
    {
        throw new NotImplementedException();
    }

    public void Insert(int index, IFunctionCallArgument item)
    {
        throw new NotImplementedException();
    }

    public void RemoveAt(int index)
    {
        throw new NotImplementedException();
    }
}
