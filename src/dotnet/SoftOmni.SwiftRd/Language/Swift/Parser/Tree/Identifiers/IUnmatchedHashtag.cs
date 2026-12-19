using System;
using System.Text;
using JetBrains.Text;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Identifiers;

public interface IUnmatchedHashtag : IReadOnlyUnmatchedHashtag
{
    void ChangeValue(string newValue);
    
    void ChangeValue(string newValue, int start);

    void ChangeValue(string newValue, int start, int count);

    void ChangeValueInRange(string newValue, int start, int end);
    
    void ChangeValue(StringBuilder newValue);
    
    void ChangeValue(StringBuilder newValue, int start);

    void ChangeValue(StringBuilder newValue, int start, int count);

    void ChangeValueInRange(StringBuilder newValue, int start, int end);
    
    void ChangeValue(StringBuffer newValue);
    
    void ChangeValue(StringBuffer newValue, int start);

    void ChangeValue(StringBuffer newValue, int start, int count);

    void ChangeValueInRange(StringBuffer newValue, int start, int end);
    
    void ChangeValue(IBuffer newValue);
    
    void ChangeValue(IBuffer newValue, int start);

    void ChangeValue(IBuffer newValue, int start, int count);

    void ChangeValueInRange(IBuffer newValue, int start, int end);
    
    void ChangeValue(ReadOnlySpan<char> newValue);
    
    void ChangeValue(ReadOnlySpan<char> newValue, int start);

    void ChangeValue(ReadOnlySpan<char> newValue, int start, int count);

    void ChangeValueInRange(ReadOnlySpan<char> newValue, int start, int end);
    
    bool CanChangeValue(string newValue);
    
    bool CanChangeValue(string newValue, int start);

    bool CanChangeValue(string newValue, int start, int count);

    bool CanChangeValueInRange(string newValue, int start, int end);
    
    bool CanChangeValue(StringBuilder newValue);
    
    bool CanChangeValue(StringBuilder newValue, int start);

    bool CanChangeValue(StringBuilder newValue, int start, int count);

    bool CanChangeValueInRange(StringBuilder newValue, int start, int end);
    
    bool CanChangeValue(StringBuffer newValue);
    
    bool CanChangeValue(StringBuffer newValue, int start);

    bool CanChangeValue(StringBuffer newValue, int start, int count);

    bool CanChangeValueInRange(StringBuffer newValue, int start, int end);
    
    bool CanChangeValue(IBuffer newValue);
    
    bool CanChangeValue(IBuffer newValue, int start);

    bool CanChangeValue(IBuffer newValue, int start, int count);

    bool CanChangeValueInRange(IBuffer newValue, int start, int end);
    
    bool CanChangeValue(ReadOnlySpan<char> newValue);
    
    bool CanChangeValue(ReadOnlySpan<char> newValue, int start);

    bool CanChangeValue(ReadOnlySpan<char> newValue, int start, int count);

    bool CanChangeValueInRange(ReadOnlySpan<char> newValue, int start, int end);
}
