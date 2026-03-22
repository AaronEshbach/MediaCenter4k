namespace MediaCenter.Abstractions;

public interface IStreamingDeviceInfo
{
    /// <summary>Unique identifier for the device (e.g. serial number or UUID).</summary>
    string Id { get; }

    /// <summary>Human-readable model or friendly name.</summary>
    string Name { get; }

    /// <summary>IP address used to reach the device on the local network.</summary>
    string IpAddress { get; }
}
