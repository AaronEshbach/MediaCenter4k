namespace MediaCenter.Abstractions;

public interface IStreamingDeviceEnumerator
{
    Task<IReadOnlyList<IStreamingDeviceInfo>> EnumerateDevicesAsync(CancellationToken cancellationToken = default);
}
