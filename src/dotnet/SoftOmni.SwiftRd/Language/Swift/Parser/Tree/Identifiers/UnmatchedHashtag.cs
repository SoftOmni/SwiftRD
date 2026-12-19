using System;
using System.Text;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.ErrorNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Identifiers;

public class UnmatchedHashtag : SwiftErrorLeafNode<SwiftCompositeNode>, IUnmatchedHashtag
{
    internal UnmatchedHashtag(IEditableBuffer underlyingBuffer)
        : base(underlyingBuffer, GenerateMessage())
    { }

    public IBuffer UnmatchedValue()
    {
        throw new NotImplementedException();
    }

    public string UnmatchedValueAsString()
    {
        throw new NotImplementedException();
    }

    public ReadOnlySpan<char> UnmatchedValueAsSpan()
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(string newValue)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(string newValue, int start)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(string newValue, int start, int count)
    {
        throw new NotImplementedException();
    }

    public void ChangeValueInRange(string newValue, int start, int end)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(StringBuilder newValue)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(StringBuilder newValue, int start)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(StringBuilder newValue, int start, int count)
    {
        throw new NotImplementedException();
    }

    public void ChangeValueInRange(StringBuilder newValue, int start, int end)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(StringBuffer newValue)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(StringBuffer newValue, int start)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(StringBuffer newValue, int start, int count)
    {
        throw new NotImplementedException();
    }

    public void ChangeValueInRange(StringBuffer newValue, int start, int end)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(IBuffer newValue)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(IBuffer newValue, int start)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(IBuffer newValue, int start, int count)
    {
        throw new NotImplementedException();
    }

    public void ChangeValueInRange(IBuffer newValue, int start, int end)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(ReadOnlySpan<char> newValue)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(ReadOnlySpan<char> newValue, int start)
    {
        throw new NotImplementedException();
    }

    public void ChangeValue(ReadOnlySpan<char> newValue, int start, int count)
    {
        throw new NotImplementedException();
    }

    public void ChangeValueInRange(ReadOnlySpan<char> newValue, int start, int end)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(string newValue)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(string newValue, int start)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(string newValue, int start, int count)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValueInRange(string newValue, int start, int end)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(StringBuilder newValue)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(StringBuilder newValue, int start)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(StringBuilder newValue, int start, int count)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValueInRange(StringBuilder newValue, int start, int end)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(StringBuffer newValue)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(StringBuffer newValue, int start)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(StringBuffer newValue, int start, int count)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValueInRange(StringBuffer newValue, int start, int end)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(IBuffer newValue)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(IBuffer newValue, int start)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(IBuffer newValue, int start, int count)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValueInRange(IBuffer newValue, int start, int end)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(ReadOnlySpan<char> newValue)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(ReadOnlySpan<char> newValue, int start)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValue(ReadOnlySpan<char> newValue, int start, int count)
    {
        throw new NotImplementedException();
    }

    public bool CanChangeValueInRange(ReadOnlySpan<char> newValue, int start, int end)
    {
        throw new NotImplementedException();
    }

    private static string GenerateMessage()
    {
        return "Unknown directive, reserved keyword or previously reserved keyword";
    }
}
