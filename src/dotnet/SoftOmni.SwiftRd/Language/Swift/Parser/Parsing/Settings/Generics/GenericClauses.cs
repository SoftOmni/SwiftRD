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
    
    #region JavaExtendsAndImplements
    
    #region JavaExtends
    
    public bool TreatExtendsIdentifierAsOperatorWhenPossible { get; } // Because of Java extends

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInArgumentLimitForTermForJavaExtends { get; }

    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInArgumentLimitForTermForJavaExtends { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInArgumentLimitGloballyForJavaExtends { get; }

    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInArgumentLimitGloballyForJavaExtends { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInParameterLimitForTermForJavaExtends { get; }

    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInParameterLimitForTermForJavaExtends { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInParameterLimitGloballyForJavaExtends { get; }

    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInParameterLimitGloballyForJavaExtends { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInArgumentLimitForTermForJavaExtends { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInArgumentLimitForTermForJavaExtends { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInArgumentLimitGloballyForJavaExtends { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInArgumentLimitGloballyForJavaExtends { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInParameterLimitForTermForJavaExtends { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInParameterLimitForTermForJavaExtends { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInParameterLimitGloballyForJavaExtends { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInParameterLimitGloballyForJavaExtends { get; }
    
    #endregion
    
    #region JavaImplements
    
    public bool TreatImplementsIdentifierAsOperatorWhenPossible { get; } // Because of Java extends

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInArgumentLimitForTermForJavaImplements { get; }

    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInArgumentLimitForTermForJavaImplements { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInArgumentLimitGloballyForJavaImplements { get; }

    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInArgumentLimitGloballyForJavaImplements { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInParameterLimitForTermForJavaImplements { get; }

    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInParameterLimitForTermForJavaImplements { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindBeforeOperatorInParameterLimitGloballyForJavaImplements { get; }

    public MaximumElementLimit MaximumAmountOfTypesBeforeOperatorInParameterLimitGloballyForJavaImplements { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInArgumentLimitForTermForJavaImplements { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInArgumentLimitForTermForJavaImplements { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInArgumentLimitGloballyForJavaImplements { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInArgumentLimitGloballyForJavaImplements { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInParameterLimitForTermForJavaImplements { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInParameterLimitForTermForJavaImplements { get; }

    public Dictionary<Type, MaximumElementLimit> MaximumAmountOfTypesOfKindAfterOperatorInParameterLimitGloballyForJavaImplements { get; }

    public MaximumElementLimit MaximumAmountOfTypesAfterOperatorInParameterLimitGloballyForJavaImplements { get; }

    #endregion
    
    #endregion

}
