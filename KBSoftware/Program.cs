using KBSoftware.Models;

namespace KBSoftware;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }

    public static byte[] ParseResponse(ReadOnlySpan<byte> targetArray, ReadOnlySpan<byte> packet)
    {
        int length = packet[2];
        int offset = packet[3] + (packet[4] << 8);
        byte[] result = targetArray.ToArray();
        if (offset + length > result.Length)
            throw new ArgumentOutOfRangeException(nameof(packet),offset,"Packet data exceeds target array size");
        
        packet.Slice(8, length).CopyTo(result.AsSpan(offset, length));

        return result;
    }

    public static byte[] BuildPacket(Commands command, byte length, ushort offset, ReadOnlySpan<byte> data, byte packetLength = 32,
        ReadOnlySpan<byte> extra = default)
    {
        if (packetLength < 32)
            throw new ArgumentOutOfRangeException(nameof(packetLength), "Packet length must be at least 32 bytes");
        Span<byte> packet = new byte[packetLength].AsSpan();
        packet[0] = 0xAA;
        packet[1] = Convert.ToByte(command);
        packet[2] = length; 
        packet[3] = Convert.ToByte(offset & 0xff); 
        packet[4] = Convert.ToByte(offset >> 8);
        if (!extra.IsEmpty)
        {
            if (!extra.TryCopyTo(packet.Slice(5)))
                throw new ArgumentOutOfRangeException(nameof(extra), extra.Length, "Extra is too long");
        }
            
        if (!data.TryCopyTo(packet.Slice(8)))
            throw new ArgumentOutOfRangeException(nameof(data), data.Length, "Data is too long");
        return packet.ToArray();
    }
}