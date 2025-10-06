namespace KBSoftware.Utils;

public static class SpanUtils
{
    public static void UpdateBuffer(this Span<byte> oldBuffer,ReadOnlySpan<byte> newBuffer , int bufferSize)
    {
        if (newBuffer.IsEmpty || newBuffer.Length != bufferSize )
            throw new ArgumentException($"Buffer must be exactly {bufferSize} bytes long", nameof(newBuffer));
        newBuffer.TryCopyTo(oldBuffer);
    }

    public static void SetRangeValue(Span<byte> buffer, int offset, int value, int min, int max, string propertyName)
    {
        if (value < min || value > max)
            throw new ArgumentOutOfRangeException(nameof(value), value, $"{propertyName} must be between {min} and {max}");

        buffer[offset] = Convert.ToByte(value);
    }

    public static bool SequenceEquals<T>(this ReadOnlySpan<T> span1, ReadOnlySpan<T> span2) where T : IEquatable<T>
    {
        
        if (span1.Length != span2.Length)
            return false;
        for (int i = 0; i < span1.Length; i++)
        {
            if (!span1[i].Equals( span2[i]))
                return false;
        }

        return true;
    }
}