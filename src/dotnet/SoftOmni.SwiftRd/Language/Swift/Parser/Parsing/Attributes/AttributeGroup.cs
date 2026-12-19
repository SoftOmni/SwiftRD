using System.Collections.Generic;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer;
using SoftOmni.SwiftRd.Language.Swift.Parser.Lexer.Tokens.Punctuators;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Attributes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Technology;
using SubEditableBuffer = SoftOmni.SwiftRd.Technology.Buffers.SubEditableBuffer;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Parsing;

public partial class SwiftParser
{
    private static partial class AttributeParser
    {
        public static IAttributeGroup? ParseAttributeGroup(SwiftLexer lexer, Settings.ISwiftParsingSettings settings, IEditableBuffer buffer,
            int currentOffset, List<ISwiftNode<SwiftCompositeNode>> children)
        {
            if (lexer.TokenType is not AtToken)
            {
                return null;
            }

            SubEditableBuffer attributeGroupBuffer = new(buffer, currentOffset);
            List<IAttribute> attributes = [];

            int subOffset = 0;
            while (true)
            {
                IAttribute? attribute = ParseAttribute(lexer, settings, attributeGroupBuffer, subOffset, children);
                if (attribute is null)
                {
                    break;
                }
                
                children.Add(attribute);
                attributes.Add(attribute);

                subOffset += attribute.GetTextLength();

                if (lexer.TokenType is AtToken)
                {
                    continue;
                }

                lexer.SavePositionState();
                int numberOfChildrenPrior = children.Count;
                
                AdvanceAndAddCommentsWhitespace(attributeGroupBuffer, subOffset, children, lexer);
                if (lexer.TokenType is AtToken)
                {
                    continue;
                }

                children.RemoveRange(numberOfChildrenPrior, children.Count - numberOfChildrenPrior);
                
                lexer.RestoreSavedPositionState();
                break;
            }

            return new AttributeGroup(attributeGroupBuffer, children, attributes);
        }
    }

    private static IAttributeGroup? ParseAttributeGroupGivenStart(SwiftLexer lexer, Settings.ISwiftParsingSettings settings, IEditableBuffer buffer,
        int currentOffset, List<ISwiftNode<SwiftCompositeNode>> children)
    {
        return AttributeParser.ParseAttributeGroup(lexer, settings, buffer, currentOffset, children);
    }
}