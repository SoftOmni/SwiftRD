namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

public readonly struct Types(
    TypeAnnotations typeAnnotations,
    TypeIdentifiers typeIdentifiers,
    TupleTypes tupleTypes,
    FunctionTypes functionTypes,
    ArrayAndDictionaryTypes arrayAndDictionaryTypes,
    OptionalTypes optionalTypes,
    ImplicitlyUnwrappedOptionalType implicitlyUnwrappedOptionalType,
    ProtocolCompositionTypes protocolCompositionType,
    OpaqueTypes opaqueTypes,
    BoxedProtocolTypes boxedProtocolTypes,
    MetatypeTypes metatypeTypes,
    ParenthesizedTypes parenthesizedTypes)
{
    public TypeAnnotations TypeAnnotations { get; } = typeAnnotations;

    public TypeIdentifiers TypeIdentifiers { get; } = typeIdentifiers;

    public TupleTypes TupleTypes { get; } = tupleTypes;

    public FunctionTypes FunctionTypes { get; } = functionTypes;

    public ArrayAndDictionaryTypes ArrayAndDictionaryTypes { get; } = arrayAndDictionaryTypes;

    public OptionalTypes OptionalTypes { get; } = optionalTypes;

    public ImplicitlyUnwrappedOptionalType ImplicitlyUnwrappedOptionalType { get; } = implicitlyUnwrappedOptionalType;

    public ProtocolCompositionTypes ProtocolCompositionType { get; } = protocolCompositionType;

    public OpaqueTypes OpaqueTypes { get; } = opaqueTypes;

    public BoxedProtocolTypes BoxedProtocolTypes { get; } = boxedProtocolTypes;

    public MetatypeTypes MetatypeTypes { get; } = metatypeTypes;

    public ParenthesizedTypes ParenthesizedTypes { get; } = parenthesizedTypes;
}