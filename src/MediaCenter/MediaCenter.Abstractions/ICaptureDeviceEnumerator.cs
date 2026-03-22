namespace MediaCenter.Abstractions;

public interface ICaptureDeviceEnumerator
{
    Task<IReadOnlyList<ICaptureDeviceInfo>> EnumerateDevicesAsync(CancellationToken cancellationToken = default);
}
