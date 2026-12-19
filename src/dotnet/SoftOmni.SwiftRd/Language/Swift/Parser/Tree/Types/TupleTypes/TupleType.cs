using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;
using SoftOmni.SwiftRd.Technology;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.TupleTypes;

public class TupleType : SwiftCompositeNode, ITupleType
{
    public OpeningParenthesis OpeningParenthesis { get; }

    private readonly List<ITupleTypeElement> _tupleElements = [];
    
    private readonly List<Comma> _commas = [];
    
    public ClosingParenthesis ClosingParenthesis { get; }

    internal TupleType(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        OpeningParenthesis openingParenthesis, List<ITupleTypeElement> tupleElements, List<Comma> commas,
        ClosingParenthesis closingParenthesis)
        : base(buffer, children)
    {
        OpeningParenthesis = openingParenthesis;
        _tupleElements = tupleElements;
        _commas = commas;
        ClosingParenthesis = closingParenthesis;
    }

    public IReadOnlyDeclaration? Declaration { get; internal set; } = null;
    
    public IReadOnlyType ActualType => this;
    
    public string TypeSignature =>
        $"{OpeningParenthesis.AsString}{string.Join(", ", _tupleElements)}{ClosingParenthesis.AsString}";

    public IReadOnlyType? SuperType => null;

    public IReadOnlyList<IReadOnlyList<IReadOnlyType>> SubTypeChains { get; } = [];
    
    public IReadOnlySet<IReadOnlyType> SubTypes { get; } = ModularVisibilityHashSet<IReadOnlyType>.Empty;

    public IReadOnlySet<string> SubTypeNames { get; } = ModularVisibilityHashSet<string>.Empty;
    
    public bool IsFromStandardLibrary { get; internal set; } = false;

    public int Size { get; }

    public IReadOnlyList<IReadOnlyTupleTypeElement> Elements => _tupleElements;

    public IReadOnlyList<Comma> Commas => _commas;

    public static TupleType CreateEmpty()
    {
        throw new NotImplementedException();
    }

    IEnumerator<IReadOnlyTupleTypeElement> IEnumerable<IReadOnlyTupleTypeElement>.GetEnumerator()
    {
        return GetEnumerator();
    }

    IReadOnlyTupleTypeElement IReadOnlyList<IReadOnlyTupleTypeElement>.this[int index] => _tupleElements[index];

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public IEnumerator<ITupleTypeElement> GetEnumerator()
    {
        throw new NotImplementedException();
    }

    public void Add(ITupleTypeElement item)
    {
        throw new NotImplementedException();
    }

    public void Clear()
    {
        throw new NotImplementedException();
    }

    public bool Contains(ITupleTypeElement item)
    {
        throw new NotImplementedException();
    }

    public void CopyTo(ITupleTypeElement[] array, int arrayIndex)
    {
        throw new NotImplementedException();
    }

    public bool Remove(ITupleTypeElement item)
    {
        throw new NotImplementedException();
    }

    public int Count { get; }
    public bool IsReadOnly { get; }
    public int IndexOf(ITupleTypeElement item)
    {
        throw new NotImplementedException();
    }

    public void Insert(int index, ITupleTypeElement item)
    {
        throw new NotImplementedException();
    }

    public void RemoveAt(int index)
    {
        throw new NotImplementedException();
    }

    public ITupleTypeElement this[int index]
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }
}