using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;
using WhitespacePolicyType = SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace.WhitespacePolicy;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;

public readonly struct Typealiases(
    Typealiases.WhitespacePolicies whitespacePolicies,
    Typealiases.TypealiasNamePolicySetting namePolicy,
    Typealiases.AssignmentEqualOperatorPolicySetting assignmentEqualOperatorPolicy,
    Typealiases.TypePolicySetting typePolicy)
{
    public WhitespacePolicies WhitespacePolicy { get; } = whitespacePolicies;

    public TypealiasNamePolicySetting NamePolicy { get; } = namePolicy;

    public AssignmentEqualOperatorPolicySetting AssignmentEqualOperatorPolicy { get; } = assignmentEqualOperatorPolicy;

    public TypePolicySetting TypePolicy { get; } = typePolicy;

    public Typealiases(TypealiasNamePolicySetting namePolicy, AssignmentEqualOperatorPolicySetting assignmentEqualOperatorPolicy,
        TypePolicySetting typePolicySetting)
        : this(WhitespacePolicies.Default(), namePolicy: namePolicy, assignmentEqualOperatorPolicy: assignmentEqualOperatorPolicy,
            typePolicy: typePolicySetting)
    { }

    // TODO: Add generic

    public enum TypealiasNamePolicySetting
    {
        AcceptOnlyIfTypeAndEqualPresent,
        AcceptIfEqualPresentEvenIfNoType,
        AcceptIfTypePresentEvenIfNoEqual,
        AcceptEvenIfTypeAndEqualNotPresent
    }

    public enum AssignmentEqualOperatorPolicySetting
    {
        AcceptOnlyIfNameAndTypePresent,
        AcceptIfNamePresentEvenIfNoType,
        AcceptIfTypePresentEvenIfNoName,
        AcceptEvenIfNameAndTypeNotPresent
    }

    public enum TypePolicySetting
    {
        AcceptOnlyIfNameAndEqualPresent,
        AcceptIfNamePresentEvenIfNoEquals,
        AcceptIfEqualsPresentEvenIfNoType,
        AcceptEvenIfNameAndEqualsNotPresent
    }

    public readonly struct WhitespacePolicies(
        WhitespacePolicy attributesAccessLevelModifierWhitespacePolicy,
        WhitespacePolicy accessLevelModifierTypealiasWhitespacePolicy,
        WhitespacePolicy attributesTypealiasWhitespacePolicy,
        WhitespacePolicy overallPreTypealiasWhitespacePolicy,
        WhitespacePolicy typealiasNameWhitespacePolicy,
        WhitespacePolicy nameEqualWhitespacePolicy,
        WhitespacePolicy equalTypeWhitespacePolicy,
        WhitespacePolicy typealiasEqualWhitespacePolicy,
        WhitespacePolicy typealiasEqualOverallWhitespacePolicy,
        WhitespacePolicy typealiasTypeWhitespacePolicy,
        WhitespacePolicy nameTypeWhitespacePolicy,
        WhitespacePolicy overallPostTypealiasWhitespacePolicy,
        WhitespacePolicy overallWhitespacePolicy)
    {
        public WhitespacePolicy AttributesAccessLevelModifierWhitespacePolicy { get; } = attributesAccessLevelModifierWhitespacePolicy;

        public WhitespacePolicy AccessLevelModifierTypealiasWhitespacePolicy { get; } = accessLevelModifierTypealiasWhitespacePolicy;

        public WhitespacePolicy AttributesTypealiasWhitespacePolicy { get; } = attributesTypealiasWhitespacePolicy;

        public WhitespacePolicy OverallPreTypealiasWhitespacePolicy { get; } = overallPreTypealiasWhitespacePolicy;

        public WhitespacePolicy TypealiasNameWhitespacePolicy { get; } = typealiasNameWhitespacePolicy;

        public WhitespacePolicy NameEqualWhitespacePolicy { get; } = nameEqualWhitespacePolicy;

        public WhitespacePolicy EqualTypeWhitespacePolicy { get; } = equalTypeWhitespacePolicy;

        public WhitespacePolicy TypealiasEqualWhitespacePolicy { get; } = typealiasEqualWhitespacePolicy;

        public WhitespacePolicy TypealiasEqualOverallWhitespacePolicy { get; } = typealiasEqualOverallWhitespacePolicy;

        public WhitespacePolicy TypealiasTypeWhitespacePolicy { get; } = typealiasTypeWhitespacePolicy;

        public WhitespacePolicy NameTypeWhitespacePolicy { get; } = nameTypeWhitespacePolicy;

        public WhitespacePolicy OverallPostTypealiasWhitespacePolicy { get; } = overallPostTypealiasWhitespacePolicy;

        public WhitespacePolicy OverallWhitespacePolicy { get; } = overallWhitespacePolicy;

        public static WhitespacePolicies Default()
        {
            return new WhitespacePolicies(WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance(),
                WhitespacePolicyType.InfiniteTolerance(), WhitespacePolicyType.InfiniteTolerance());
        }
    }
}
