namespace KBSoftware.Models.Packets;

public interface IPacketModel
{
    public void UpdateBuffer(ReadOnlySpan<byte> newBuffer);
    public ReadOnlySpan<byte> GetBuffer();
}