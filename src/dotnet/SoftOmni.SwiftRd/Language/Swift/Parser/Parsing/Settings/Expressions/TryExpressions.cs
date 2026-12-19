using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Whitespace;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Expressions;

public readonly struct TryExpressions(TryExpressions.LocalWhitespacePolicies whitespacePolicies)
{
    public LocalWhitespacePolicies WhitespacePolicies { get; } = whitespacePolicies;
    
    public readonly struct LocalWhitespacePolicies(WhitespacePolicy tryToQuestionMarkPolicy, WhitespacePolicy tryToExclamationMarkPolicy)
    {
        public WhitespacePolicy TryToQuestionMarkPolicy { get; } = tryToQuestionMarkPolicy;
        
        public WhitespacePolicy TryToExclamationMarkPolicy { get; } = tryToExclamationMarkPolicy;
    }
}
