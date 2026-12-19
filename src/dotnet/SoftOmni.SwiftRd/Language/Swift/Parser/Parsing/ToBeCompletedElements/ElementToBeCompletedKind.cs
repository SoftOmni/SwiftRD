namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements;

public enum ElementToBeCompletedKind
{
    #region Declarations
    
    Declaration,
    
    MainTopLevelDeclaration,
    TopLevelDeclaration,
    ImportDeclaration,
    PropertyDeclaration, // get, set, borrow, consume
    TypeAliasDeclaration,
    FunctionDeclaration,
    MemberContainingDeclarationDeclaration, // Classes, Structures, Actors, Protocols, Extensions
    EnumerationDeclaration,
    InitializerDeclaration,
    DeInitializerDeclaration,
    SubscriptDeclaration,
    MacroDeclaration,
    OperatorDeclaration,
    PrecedenceGroupDeclaration,
    
    #endregion

    #region Statements

    StandardStatement,
    
    ForInStatement,
    CStyleForLoopStatement,
    WhileStatement,
    RepeatWhileStatement,
    IfStatement,
    GuardStatement,
    SwitchStatement,
    LabeledStatement,
    BreakStatement,
    ContinueStatement,
    FallthroughStatement,
    ReturnStatement,
    ThrowStatement,
    DeferStatement,
    DoStatement,
    ConditionalCompilationBlock,
    LineControlStatement,
    AvailabilityCondition,
    CompilerDiagnosticStatement,

    #endregion

    #region Expressions

    Expression,
    
    PrefixExpression,
    PostfixExpression,
    PrimaryExpression,
    TryExpression,
    InOutExpression,
    AwaitExpression,
    ConditionalOperatorExpression,
    TypeCastingOperatorExpression,
    IdentifierGenericExpression,
    SelfExpression,
    SuperExpression,
    ConditionalExpression,
    ClosureExpression,
    ImplicitMemberExpression,
    ParenthesizedExpression,
    TupleExpression,
    MacroExpansionExpression,
    KeyPathExpression,
    SelectorExpression,
    KeyPathStringExpression,
    FunctionCallExpression,
    InitializerExpression,
    ExplicitMemberExpression,
    SubscriptExpression,
    ForcedValueExpression,
    OptionalChainingExpression,

    #endregion

    #region Types

    Type,
    
    TypeIdentifier,
    TupleType,
    FunctionType,
    ArrayOrDictionaryType,
    OptionalType,
    ImplicitlyUnwrappedType,
    ProtocolCompositionType,
    OpaqueType,
    BoxedProtocolType,
    MetatypeType,
    TypeInheritanceClause,

    #endregion

    #region Patterns

    Pattern,
    
    ValueBindingPattern,
    TuplePattern,
    EnumerationCasePattern,
    OptionalPattern,
    TypeCastingPattern,
    ExpressionPattern,

    #endregion
    
    #region Attributes

    Attribute,

    #endregion

    #region Generics

    GenericClause, // Mixed Generic Parameter/Argument Clause with potentially allowed wheres
    GenericParameterClause,
    GenericWhereClause,
    GenericArgumentClause, 

    #endregion
    
    #region Literals

    Literal,
    
    StringLiteral,
    MultilineStringLiteral,
    InterpolatedValue,

    #endregion

    DispatchOrder,
    BracePolicy
}
