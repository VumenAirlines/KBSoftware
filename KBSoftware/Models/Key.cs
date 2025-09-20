using KBSoftware.Models.Enums;

namespace KBSoftware.Models;

public class Key( PacketIndex packetIndex, KeyOption keyValue,  string keyName, string stringValue)
{
    public PacketIndex PacketIndex { get; init; } = packetIndex;
    public KeyOption KeyValue { get; set; } = keyValue;
    public string KeyName { get; init; } = keyName;
    public string StringValue { get; set; } = stringValue;

    public override string ToString()
    {
        return $"Key at {PacketIndex}, {KeyName} has value {KeyValue.Value} with type {KeyValue.KeyType} displayed as {StringValue} ";
    }
}
