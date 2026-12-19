using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Braces;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Types;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Generics;

public readonly struct GenericClauses
{
    public BracePolicy BracePolicy { get; }

    public bool AllowMixingArgumentClausesAndParameterClauses { get; }

    public bool WhereClauseAfterGenericParameterCausesStopInClauseParsing { get; }

    public bool WhereClauseAfterGenericArgumentCausesStopInClauseParsing { get; }

    public bool LeadingWhereClauseCausesStopInClauseParsing { get; }

    public bool AllowEqualsOperatorInGenericParameter { get; }

    public bool AllowGenericOperatorsInGenericParameter { get; }

    public bool AllowGenericOperatorsInGenericArgument { get; }

    public MaximumElementLimit MaximumWhereClausesBeforeParsingStopsForGenericClauseLimit { get; }

    public TypeIdentifiers LocalTypeIdentifierSettings { get; }

    public Type[] AllowedTypesBeforeColonAsParameter { get; }

    public Type[] AllowedTypesAfterColonAsParameter { get; }

    public Type[] AllowedTypesBeforeColonAsArgument { get; }

    public Type[] AllowedTypesAfterColonAsArgument { get; }

    public Type[] AllowedTypesBeforeEqualsAsArgument { get; }

    public Type[] AllowedTypesAfterEqualsAsArgument { get; }

    public bool AllowFunctionTypesAsParametersBeforeColon { get; }

    public bool AllowArrayTypesAsParametersBeforeColon { get; }

    public bool MultipleTypesTreatedAsSeparateTerms { get; }
    
    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInArgumentLimit { get; }
    
    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInParameterLimit { get; }
    
    public MaximumElementLimit

}
