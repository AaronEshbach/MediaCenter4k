namespace MediaCenter.Abstractions;

public interface IStreamingDevice : IAsyncDisposable
{
    IStreamingDeviceInfo DeviceInfo { get; }

    // ── App control ────────────────────────────────────────────────────────────

    /// <summary>Launches an installed app by its ID.</summary>
    Task LaunchAppAsync(string appId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Launches an installed app and deep-links directly into specific content.
    /// </summary>
    Task PlayContentAsync(string appId, string contentId, string mediaType,
        CancellationToken cancellationToken = default);

    // ── Remote control ─────────────────────────────────────────────────────────

    /// <summary>Simulates pressing and releasing a remote button.</summary>
    Task SendKeyPressAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Simulates pressing (but not releasing) a remote button.</summary>
    Task SendKeyDownAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Simulates releasing a remote button.</summary>
    Task SendKeyUpAsync(string key, CancellationToken cancellationToken = default);

    // ── Queries ────────────────────────────────────────────────────────────────

    /// <summary>Returns the list of apps installed on the device.</summary>
    Task<IReadOnlyList<IStreamingApp>> GetInstalledAppsAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the currently active app, or null if the home screen is active.</summary>
    Task<IStreamingApp?> GetActiveAppAsync(CancellationToken cancellationToken = default);
}
