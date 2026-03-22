namespace MediaCenter.Abstractions;

public interface ICaptureDevice : IAsyncDisposable
{
    ICaptureDeviceInfo DeviceInfo { get; }
    bool IsCapturing { get; }

    Task InitializeAsync(ICaptureDeviceInfo deviceInfo, CancellationToken cancellationToken = default);
    Task StartCaptureAsync(CancellationToken cancellationToken = default);
    Task StopCaptureAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Extends <see cref="ICaptureDevice"/> with a typed preview source so that
/// UI layers can bind to the platform-specific object (e.g. <c>MediaCapture</c>)
/// without casting.
/// </summary>
public interface ICaptureDevice<TPreviewSource> : ICaptureDevice where TPreviewSource : class
{
    /// <summary>
    /// The preview source, available after <see cref="ICaptureDevice.InitializeAsync"/>
    /// completes. Null before initialization or after disposal.
    /// </summary>
    TPreviewSource? PreviewSource { get; }
}

