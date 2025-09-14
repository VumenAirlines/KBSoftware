namespace KBSoftware.Utils;

public static class BoolPropUtils
{
    public static bool GetBoolValue(ReadOnlySpan<byte> buffer,int offset) => buffer[offset] == 1;
    
    public static void SetBoolValue(Span<byte> buffer, int offset, bool value) => buffer[offset] = value ? (byte)1 : (byte)0;
}