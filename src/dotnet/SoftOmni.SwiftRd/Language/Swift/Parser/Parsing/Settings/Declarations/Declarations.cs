namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct Declarations(
    Imports imports,
    Constants constants,
    Variables variables,
    Typealiases typealiases,
    Functions functions,
    Enums enums,
    Structures structures,
    Classes classes,
    Actors actors,
    Protocols protocols,
    Extensions extensions,
    UnknownMemberWithDeclaration unknownMembersWithDeclaration)
{
    public Imports Imports { get; } = imports;

    public Constants Constants { get; } = constants;

    public Variables Variables { get; } = variables;

    public Typealiases Typealiases { get; } = typealiases;

    public Functions Functions { get; } = functions;

    public Enums Enums { get; } = enums;

    public Structures Structures { get; } = structures;

    public Classes Classes { get; } = classes;

    public Actors Actors { get; } = actors;

    public Protocols Protocols { get; } = protocols;

    public Extensions Extensions { get; } = extensions;
    
    public UnknownMemberWithDeclaration UnknownMembersWithDeclaration { get; } = unknownMembersWithDeclaration;
}
