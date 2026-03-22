using MediaCenter.Abstractions;
using Windows.Devices.Enumeration;
using Windows.Media.Devices;

namespace MediaCenter.CaptureDevice.MediaFoundation;

public sealed class WindowsMediaFoundationCaptureDeviceEnumerator : ICaptureDeviceEnumerator
{
    public async Task<IReadOnlyList<ICaptureDeviceInfo>> EnumerateDevicesAsync(CancellationToken cancellationToken = default)
    {
        var selector = MediaDevice.GetVideoCaptureSelector();
        var devices = await DeviceInformation.FindAllAsync(selector).AsTask(cancellationToken);
        return devices.Select(d => new WindowsMediaFoundationCaptureDeviceInfo(d)).ToList();
    }
}
