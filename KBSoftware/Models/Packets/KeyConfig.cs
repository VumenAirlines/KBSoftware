using KBSoftware.Models.Enums;
using KBSoftware.Utils;

namespace KBSoftware.Models.Packets;

public class KeyConfig(bool devMode = false) : IPacketModel
{
    private const int BufferSize = 512;
    private const int KeyboardSize = 82;
    private readonly byte[] _keyConfigBuffer = new byte[BufferSize];
    private Span<byte> BufferSpan => _keyConfigBuffer.AsSpan();
    
    private readonly byte[] _emptyKeyData = new byte[] { 0, 0, 0, 0 };
    
    public ReadOnlySpan<byte> KeyConfigBuffer => BufferSpan;
    
    public bool DevMode { get; } = devMode;
    
    
    public ReadOnlySpan<byte> GetBuffer() => KeyConfigBuffer;
    public Key[] GetKeys()
    {
        List<Key> result = new List<Key>(KeyboardSize);
        result.AddRange(Enum.GetValues<PacketIndex>().Where(p=>p != PacketIndex.Fn).Select(GetKey));

        return result.ToArray();
    }

    public Key GetKey(PacketIndex packetIndex)
    {
        KeyOption keyOption;
        var keyData = KeyConfigBuffer.Slice((int)packetIndex * 4, 4);
        if (keyData.IsEmpty || keyData.SequenceEqual(_emptyKeyData))
            keyOption = packetIndex switch
            {
                PacketIndex.LCtrl or PacketIndex.RCtrl or
                    PacketIndex.LAlt or PacketIndex.RAlt or
                    PacketIndex.LShift or PacketIndex.RShift or
                    PacketIndex.Win => KeyOptions.SpecialKeys[KeyOptions.DefaultSpecialKeymap[packetIndex]],
                PacketIndex.Fn => throw new NotImplementedException(),
                _ => KeyOptions.NormalKeys[KeyOptions.DefaultNormalKeymap[packetIndex]],
            };
        else 
            keyOption = DecodeKeyData(keyData, DevMode);
        return new Key( packetIndex, keyOption, packetIndex.ToString(), keyOption.KeyName);
    }

    public void SetKey(PacketIndex packetIndex, KeyOption keyOption)
    {
        if (packetIndex == PacketIndex.Fn)
            throw new NotImplementedException();
        var encoded = EncodeKeyData(keyOption, DevMode);
        if (!encoded.AsSpan().TryCopyTo(BufferSpan.Slice((int)packetIndex * 4, 4)))
            throw new ArgumentException("Invalid KeyOption",nameof(keyOption));
    }
    public void UpdateBuffer(ReadOnlySpan<byte> newBuffer)
    {
        BufferSpan.UpdateBuffer(newBuffer, BufferSize);
    }
    public static byte[] EncodeKeyData(KeyOption keyData, bool devMode)
    {
        byte[] packet = [2, 0, 0, 0];
        switch (keyData.KeyType)
        {
            case KeyType.Special:
                packet[1] = Convert.ToByte(keyData.Value);
                break;
            case KeyType.Mouse:
                if (keyData.MouseType is not { } mouseType)
                    throw new ArgumentException("Mouse type must be set for mouse keys", nameof(keyData));
                packet[0] = 1;
                packet[1] = mouseType is MouseType.Button ? (byte)1 : (byte)3;
                packet[2] = Convert.ToByte(keyData.Value);
                break;
           case KeyType.Normal:
               packet[2] = Convert.ToByte(keyData.Value); 
               break;
           case KeyType.Media:
                ushort mediaValue = Convert.ToUInt16(keyData.Value);
                packet[0] = 3;
                packet[1] = Convert.ToByte(mediaValue & 0xff);
                packet[2] = Convert.ToByte((mediaValue >> 8) & 0xff);
               break;
           case KeyType.Meta:
                if (!devMode) 
                    throw new NotSupportedException("Developer mode is not enabled");

                int metaValue = keyData.Value;
                packet[0] = 13;
                packet[1] =  Convert.ToByte((metaValue >> 16) & 0xff);
                packet[2] = Convert.ToByte((metaValue >> 8) & 0xff);
                packet[3] = Convert.ToByte(metaValue & 0xff); 
                break;
           default:
                throw new ArgumentException($"Key type '{keyData.KeyType}' is not recognized", nameof(keyData));
        }

        return packet;
    }
    public static KeyOption DecodeKeyData(ReadOnlySpan<byte> packet,bool devMode)
    {
        if (packet.Length < 4)
            throw new ArgumentException("Packet must be at least 4 bytes long", nameof(packet));
        if (!Enum.IsDefined(typeof(KeyType), packet[0]))
            throw new ArgumentOutOfRangeException(nameof(packet), packet[0], "Invalid KeyType value");
        KeyType keyType = (KeyType)packet[0];

        return keyType switch
        {
            KeyType.Special => DecodeSpecialKey(packet),
            KeyType.Mouse => DecodeMouseKey(packet),
            KeyType.Normal => DecodeNormalKey(packet),
            KeyType.Media => DecodeMediaKey(packet),
            KeyType.Meta => DecodeMetaKey(packet, devMode),
            _ => throw new ArgumentException($"Key type '{keyType}' is not supported", nameof(packet))
        };

    }

    private static KeyOption DecodeMouseKey(ReadOnlySpan<byte> packet)
    {
        int mouseValue =packet[2];
        if (!Enum.IsDefined(typeof(MouseType), packet[1]))
            throw new ArgumentOutOfRangeException(nameof(packet), packet[1], "Invalid MouseType value");
        MouseType mouseType = (MouseType)packet[1];
                
        if (mouseType is MouseType.Button && KeyOptions.MouseButtonKeys.TryGetValue(mouseValue, out var result) || 
            mouseType is MouseType.Wheel && KeyOptions.MouseWheelKeys.TryGetValue(mouseValue, out result))
            return result;
        throw new ArgumentException($"Unknown mouse {mouseType.ToString()} key value: {mouseValue}", nameof(packet));
    }

    private static KeyOption DecodeSpecialKey(ReadOnlySpan<byte> packet)
    {
        int specialValue = packet[1];
        if (!KeyOptions.SpecialKeys.TryGetValue(specialValue, out var result) )
            throw new ArgumentException($"Unknown special key value: {specialValue}", nameof(packet));
        return result;
    }
    private static KeyOption DecodeNormalKey(ReadOnlySpan<byte> packet)
    {
        int normalValue = packet[2];
        if (!KeyOptions.NormalKeys.TryGetValue(normalValue, out var result))
            throw new ArgumentException($"Unknown normal key value: {normalValue}", nameof(packet));
            
        return result;
    }
    private static KeyOption DecodeMediaKey(ReadOnlySpan<byte> packet)
    {
        int mediaValue = packet[1] | (packet[2] << 8);
        
        if (!KeyOptions.MediaKeys.TryGetValue(mediaValue, out var result))
            throw new ArgumentException($"Unknown media key value: {mediaValue}", nameof(packet));
            
        return result;
    }
    private static KeyOption DecodeMetaKey(ReadOnlySpan<byte> packet, bool devMode)
    {
        if (!devMode)
            throw new NotSupportedException("Developer mode is required for Meta key types");
            
        int metaValue = (packet[1] << 16) | (packet[2] << 8) | packet[3];
        
        //todo: meta keys might brick so nono
        throw new NotImplementedException($"Meta key decoding not yet implemented (value: {metaValue})");
    }
}