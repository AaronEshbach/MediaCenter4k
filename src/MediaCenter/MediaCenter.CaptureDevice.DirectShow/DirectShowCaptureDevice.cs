using MediaCenter.Abstractions;

namespace MediaCenter.CaptureDevice.DirectShow
{
    public class DirectShowCaptureDevice(Guid deviceId) : ICaptureDevice
    {
        public Guid DeviceId => deviceId;

        public async Task<Stream> CaptureStreamAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
