using MediaCenter.Abstractions;
using Windows.Devices.Enumeration;

namespace MediaCenter.CaptureDevice.MediaFoundation;

public sealed class WindowsMediaFoundationCaptureDeviceInfo : ICaptureDeviceInfo
{
    internal WindowsMediaFoundationCaptureDeviceInfo(DeviceInformation deviceInformation)
    {
        Id = deviceInformation.Id;
        Name = deviceInformation.Name;
    }

    public string Id { get; }
    public string Name { get; }
}
