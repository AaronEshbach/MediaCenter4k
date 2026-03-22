using MediaCenter.Abstractions;

namespace MediaCenter.StreamingDevice.Roku;

public sealed class RokuDeviceInfo : IStreamingDeviceInfo
{
    internal RokuDeviceInfo(string id, string name, string ipAddress)
    {
        Id = id;
        Name = name;
        IpAddress = ipAddress;
    }

    /// <inheritdoc />
    public string Id { get; }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string IpAddress { get; }

    public override string ToString() => $"{Name} @ {IpAddress}";
}
