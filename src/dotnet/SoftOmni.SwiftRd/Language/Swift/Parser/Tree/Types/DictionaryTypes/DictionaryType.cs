using System;
using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Punctuators;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Types.DictionaryTypes;

public class DictionaryType : SwiftCompositeNode, IDictionaryType
{
    public OpeningSquareBracket OpeningSquareBracket { get; }

    public IType KeyType { get; private set; }
    
    public Colon Colon { get; }
    
    public IType ValueType { get; private set; }
    
    public ClosingSquareBracket ClosingSquareBracket { get; }

    internal DictionaryType(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        OpeningSquareBracket openingSquareBracket, IType keyType, Colon colon, IType valueType,
        ClosingSquareBracket closingSquareBracket)
        : base(buffer, children)
    {
        OpeningSquareBracket = openingSquareBracket;
        KeyType = keyType;
        Colon = colon;
        ValueType = valueType;
        ClosingSquareBracket = closingSquareBracket;

        ActualType = GenerateDictionaryUnderlyingType();
    }

    IReadOnlyType IReadOnlyDictionaryType.KeyType => KeyType;
    
    IReadOnlyType IReadOnlyDictionaryType.ValueType => ValueType;

    public IReadOnlyDeclaration? Declaration => ActualType.Declaration;
    
    public IReadOnlyType ActualType { get; }
    
    public string TypeSignature => $"Dictionary<{KeyType.TypeSignature}, {ValueType.TypeSignature}>";

    public IReadOnlyType? SuperType => ActualType.SuperType;

    public IReadOnlyList<IReadOnlyList<IReadOnlyType>> SubTypeChains => ActualType.SubTypeChains;

    public IReadOnlySet<IReadOnlyType> SubTypes => ActualType.SubTypes;

    public IReadOnlySet<string> SubTypeNames => ActualType.SubTypeNames;

    public bool IsFromStandardLibrary => ActualType.IsFromStandardLibrary;

    public int Size => ActualType.Size;

    public void ChangeKeyType(IType keyType)
    {
        throw new NotImplementedException();
    }

    public void ChangeValueType(IType valueType)
    {
        throw new NotImplementedException();
    }

    private IReadOnlyType GenerateDictionaryUnderlyingType()
    {
        throw new NotImplementedException();
    }
}