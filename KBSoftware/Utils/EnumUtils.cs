namespace KBSoftware.Utils;

public static class EnumUtils
{
    public static T GetEnumValue<T>(ReadOnlySpan<byte> buffer, int offset, string propertyName) where T : struct, Enum
    {
        if (Enum.GetUnderlyingType(typeof(T)) != typeof(byte))
            throw new InvalidOperationException($"{typeof(T).Name} must be byte backed");

        byte value = buffer[offset];

        if (!Enum.IsDefined(typeof(T), value))
            throw new ArgumentOutOfRangeException(propertyName, value, $"Invalid {propertyName} value");

        return (T)(object)value; 
    }

    public static void SetEnumValue<T>(Span<byte> buffer, int offset, T value, string propertyName) where T : struct, Enum
    {
        if (Enum.GetUnderlyingType(typeof(T)) != typeof(byte))
            throw new InvalidOperationException($"{typeof(T).Name} must be byte backed");

        if (!Enum.IsDefined(value))
            throw new ArgumentOutOfRangeException(nameof(value), value, $"Invalid {propertyName} value");

        buffer[offset] = (byte)(object)value; 
    }
}