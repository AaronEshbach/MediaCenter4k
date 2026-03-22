using MediaCenter.Abstractions;
using Windows.Media.Capture;
using Windows.Media.Capture.Frames;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace MediaCenter.CaptureDevice.MediaFoundation;

public sealed class WindowsMediaFoundationCaptureDevice : ICaptureDevice<MediaPlayer>
{
    private MediaCapture? _mediaCapture;
    private MediaPlayer? _mediaPlayer;

    public ICaptureDeviceInfo DeviceInfo { get; private set; } = null!;
    public bool IsCapturing { get; private set; }

    /// <inheritdoc />
    public MediaPlayer? PreviewSource => _mediaPlayer;

    public async Task InitializeAsync(ICaptureDeviceInfo deviceInfo, CancellationToken cancellationToken = default)
    {
        if (deviceInfo is not WindowsMediaFoundationCaptureDeviceInfo wfInfo)
            throw new ArgumentException(
                $"Expected a {nameof(WindowsMediaFoundationCaptureDeviceInfo)}.", nameof(deviceInfo));

        DeviceInfo = deviceInfo;

        var capture = new MediaCapture();
        var settings = new MediaCaptureInitializationSettings
        {
            VideoDeviceId = wfInfo.Id,
            StreamingCaptureMode = StreamingCaptureMode.Video,
            MemoryPreference = MediaCaptureMemoryPreference.Cpu,
        };

        await capture.InitializeAsync(settings).AsTask(cancellationToken);

        // Prefer a dedicated preview stream; fall back to the first colour source.
        var frameSource = capture.FrameSources.Values
            .FirstOrDefault(s => s.Info.MediaStreamType == MediaStreamType.VideoPreview
                              && s.Info.SourceKind     == MediaFrameSourceKind.Color)
            ?? capture.FrameSources.Values
                       .FirstOrDefault(s => s.Info.SourceKind == MediaFrameSourceKind.Color);

        if (frameSource is null)
            throw new InvalidOperationException(
                "No colour video frame source found on the selected capture device.");

        var mediaSource = MediaSource.CreateFromMediaFrameSource(frameSource);
        var player = new MediaPlayer
        {
            Source = mediaSource,
            RealTimePlayback = true,
        };

        _mediaCapture = capture;
        _mediaPlayer = player;
    }

    public Task StartCaptureAsync(CancellationToken cancellationToken = default)
    {
        if (_mediaPlayer is null)
            throw new InvalidOperationException(
                $"Call {nameof(InitializeAsync)} before starting capture.");

        _mediaPlayer.Play();
        IsCapturing = true;
        return Task.CompletedTask;
    }

    public Task StopCaptureAsync(CancellationToken cancellationToken = default)
    {
        if (_mediaPlayer is null || !IsCapturing)
            return Task.CompletedTask;

        _mediaPlayer.Pause();
        IsCapturing = false;
        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        if (IsCapturing)
            await StopCaptureAsync();

        _mediaPlayer?.Dispose();
        _mediaPlayer = null;

        _mediaCapture?.Dispose();
        _mediaCapture = null;
    }
}
