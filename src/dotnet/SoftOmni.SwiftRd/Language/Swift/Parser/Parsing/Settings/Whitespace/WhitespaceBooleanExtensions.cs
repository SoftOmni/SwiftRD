namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

internal static class WhitespaceBooleanExtensions
{
    public static int ToleranceValue(this bool booleanValue)
    {
        return booleanValue ? MaximumElementLimit.InfiniteQuantityTolerated : MaximumElementLimit.NoTolerance;
    }
}
