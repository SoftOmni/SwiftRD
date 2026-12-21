using System.Collections.Generic;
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
    
    #region AllowedAndMultipleTypes

    public Type[] AllowedTypesBeforeColonAsParameter { get; }

    public Type[] AllowedTypesAfterColonAsParameter { get; }

    public Type[] AllowedTypesBeforeColonAsArgument { get; }

    public Type[] AllowedTypesAfterColonAsArgument { get; }

    public Type[] AllowedTypesBeforeEqualsAsArgument { get; }

    public Type[] AllowedTypesAfterEqualsAsArgument { get; }

    public bool AllowFunctionTypesAsParametersBeforeColon { get; }

    public bool AllowArrayTypesAsParametersBeforeColon { get; }

    public bool MultipleTypesTreatedAsSeparateTerms { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInArgumentLimitForTerm { get; }
    
    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInArgumentLimitForTerm { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInArgumentLimitGlobally { get; }
    
    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInArgumentLimitGlobally { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInParameterLimitForTerm { get; }
    
    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInParameterLimitForTerm { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInParameterLimitGlobally { get; }
    
    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInParameterLimitGlobally { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInArgumentLimitForTerm { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInArgumentLimitForTerm { get; }
    
    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInArgumentLimitGlobally { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInArgumentLimitGlobally { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInParameterLimitForTerm { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInParameterLimitForTerm { get; }
    
    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInParameterLimitGlobally { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInParameterLimitGlobally { get; }
    
    #endregion
    

}
