using KBSoftware.Models.Enums;

namespace KBSoftware.Models;

public class Key(int id, PacketIndex packetIndex, KeyOption keyValue,  string keyName, string stringValue)
{
    public int Id { get; init; } = id;
    public PacketIndex PacketIndex { get; init; } = packetIndex;
    public KeyOption KeyValue { get; set; } = keyValue;
    public string KeyName { get; init; } = keyName;
    public string StringValue { get; set; } = stringValue;

}
