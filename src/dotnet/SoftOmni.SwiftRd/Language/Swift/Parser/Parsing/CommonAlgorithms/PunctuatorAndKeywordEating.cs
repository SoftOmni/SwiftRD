using System.Collections.Generic;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Keywords;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.WhitespaceAndComments;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.Settings.Declarations;
using SoftOmni.SwiftRd.Language.Swift.Parser.Parsing.ToBeCompletedElements;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing;

public partial class SwiftParser
{
    private static bool EatKeywords(SwiftLexer lexer, int currentOffset, ElementToBeCompleted elementToBeCompleted,
        IReadOnlyDictionary<SwiftKeywordToken, Imports.KeywordRestriction> allowedKeywords
    )
    {
        int lastTokenIndex = -1;
        Dictionary<SwiftKeywordToken, (int span, int overall)> keywordSights = [];
        while (lexer.TokenType is SwiftKeywordToken keywordToken)
        {
            if (!keywordSights.ContainsKey(keywordToken))
            {
                keywordSights[keywordToken] = (0, 0);
            }

            (int currentSpan, int overallCount) = keywordSights[keywordToken];
            if (lastTokenIndex != keywordToken.Index)
            {
                keywordSights[keywordToken] = (1, overallCount + 1);
            }
            else
            {
                keywordSights[keywordToken] = (currentSpan + 1, overallCount + 1);
                currentSpan += 1;
            }

            overallCount += 1;
            if (!allowedKeywords.TryGetValue(keywordToken, out Imports.KeywordRestriction keywordRestriction))
            {
                return false;
            }

            if (keywordRestriction.Overall.IsAllowed(overallCount))
            {
                return false;
            }

            if (keywordRestriction.Consecutive.IsAllowed(currentSpan))
            {
                return false;
            }

            lastTokenIndex = keywordToken.Index;
            AdvanceAndAddCommentsWhitespace(elementToBeCompleted.Buffer, currentOffset, elementToBeCompleted.Children,
                lexer);
        }

        return true;
    }

    private static bool EatPunctuators(
        SwiftLexer lexer, int currentOffset, ElementToBeCompleted elementToBeCompleted,
        IReadOnlyDictionary<PunctuatorToken, Imports.PunctuatorRestriction> allowedPunctuators)
    {
        AdvanceAndAddCommentsWhitespace(elementToBeCompleted.Buffer, currentOffset, elementToBeCompleted.Children, lexer);
        Dictionary<PunctuatorToken, Imports.PunctuatorRestriction> punctuatorTokens =
            PreparePunctuatorTokensCountAndLimitDictionary(allowedPunctuators);

        Dictionary<PunctuatorToken, (int currentSpan, int consecutive, int overall)> punctuatorCounts = [];
        foreach (KeyValuePair<PunctuatorToken, Imports.PunctuatorRestriction> punctuatorRestriction in
                 punctuatorTokens)
        {
            punctuatorCounts.Add(punctuatorRestriction.Key, (0, 0, 0));
        }

        PunctuatorToken? previousPunctuator = null;
        while (true)
        {
            if (lexer.TokenType is not PunctuatorToken and not WhitespaceToken and not NewLineToken)
            {
                return true;
            }

            if (lexer.TokenType is WhitespaceToken or NewLineToken)
            {
                // TODO
                foreach (KeyValuePair<PunctuatorToken, (int currentSpan, int consecutive, int overall)>
                             punctuatorCount in punctuatorCounts)
                {
                    punctuatorCounts[punctuatorCount.Key] = (0, 0, punctuatorCount.Value.overall);
                }

                continue;
            }

            if (lexer.TokenType is not PunctuatorToken punctuatorToken)
            {
                // TODO: Log me, should never happen
                return true;
            }

            if (previousPunctuator is not null && previousPunctuator.Index != punctuatorToken.Index)
            {
                punctuatorCounts[previousPunctuator] = (punctuatorCounts[previousPunctuator].currentSpan,
                    0, punctuatorCounts[previousPunctuator].overall);
            }

            punctuatorCounts[punctuatorToken] = (punctuatorCounts[punctuatorToken].currentSpan + 1,
                punctuatorCounts[punctuatorToken].consecutive + 1, punctuatorCounts[punctuatorToken].overall + 1);

            if (punctuatorTokens[punctuatorToken].Overall.IsAllowed(punctuatorCounts[punctuatorToken].overall) ||
                punctuatorTokens[punctuatorToken].PerSpan
                    .IsAllowed(punctuatorCounts[punctuatorToken].currentSpan) ||
                punctuatorTokens[punctuatorToken].Consecutive
                    .IsAllowed(punctuatorCounts[punctuatorToken].consecutive)
               )
            {
                return false;
            }

            previousPunctuator = punctuatorToken;
        }
    }
    
    private static Dictionary<PunctuatorToken, Imports.PunctuatorRestriction>
        PreparePunctuatorTokensCountAndLimitDictionary(
            IReadOnlyDictionary<PunctuatorToken, Imports.PunctuatorRestriction> punctuatorLimitDictionary)
    {
        Dictionary<PunctuatorToken, Imports.PunctuatorRestriction> punctuatorsTokensCountAndLimit = [];

        foreach (KeyValuePair<PunctuatorToken, Imports.PunctuatorRestriction> maximumElementLimitPair in
                 punctuatorLimitDictionary)
        {
            if (maximumElementLimitPair.Value.IsNotAllowed())
            {
                continue;
            }

            punctuatorsTokensCountAndLimit.Add(maximumElementLimitPair.Key, maximumElementLimitPair.Value);
        }

        return punctuatorsTokensCountAndLimit;
    }
}
