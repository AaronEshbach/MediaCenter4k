using System.Net.Http;
using System.Xml.Linq;
using MediaCenter.Abstractions;

namespace MediaCenter.StreamingDevice.Roku;

/// <summary>
/// Controls a Roku device via the External Control Protocol (ECP) over HTTP.
/// Base URL: http://[device-ip]:8060/
/// </summary>
public sealed class RokuStreamingDevice : IStreamingDevice
{
    private readonly HttpClient _http;
    private bool _ownsHttpClient;

    /// <summary>
    /// Creates a device instance bound to the given <paramref name="deviceInfo"/>.
    /// An <see cref="HttpClient"/> is created internally; it is disposed with this instance.
    /// </summary>
    public RokuStreamingDevice(RokuDeviceInfo deviceInfo)
        : this(deviceInfo, CreateHttpClient(deviceInfo), ownsClient: true) { }

    /// <summary>
    /// Creates a device instance using a caller-supplied <see cref="HttpClient"/>.
    /// The caller retains ownership of the client and is responsible for disposing it.
    /// </summary>
    public RokuStreamingDevice(RokuDeviceInfo deviceInfo, HttpClient httpClient)
        : this(deviceInfo, httpClient, ownsClient: false) { }

    private RokuStreamingDevice(RokuDeviceInfo deviceInfo, HttpClient httpClient, bool ownsClient)
    {
        DeviceInfo = deviceInfo;
        _http = httpClient;
        _ownsHttpClient = ownsClient;
    }

    /// <inheritdoc />
    public IStreamingDeviceInfo DeviceInfo { get; }

    // ── App control ────────────────────────────────────────────────────────────

    /// <inheritdoc />
    public async Task LaunchAppAsync(string appId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(appId);
        await PostAsync($"launch/{Uri.EscapeDataString(appId)}", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task PlayContentAsync(string appId, string contentId, string mediaType,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(appId);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentId);
        ArgumentException.ThrowIfNullOrWhiteSpace(mediaType);

        var url = $"launch/{Uri.EscapeDataString(appId)}" +
                  $"?contentID={Uri.EscapeDataString(contentId)}" +
                  $"&mediaType={Uri.EscapeDataString(mediaType)}";

        await PostAsync(url, cancellationToken).ConfigureAwait(false);
    }

    // ── Remote control ─────────────────────────────────────────────────────────

    /// <inheritdoc />
    public async Task SendKeyPressAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        await PostAsync($"keypress/{key}", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task SendKeyDownAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        await PostAsync($"keydown/{key}", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task SendKeyUpAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        await PostAsync($"keyup/{key}", cancellationToken).ConfigureAwait(false);
    }

    // ── Queries ────────────────────────────────────────────────────────────────

    /// <inheritdoc />
    public async Task<IReadOnlyList<IStreamingApp>> GetInstalledAppsAsync(
        CancellationToken cancellationToken = default)
    {
        var xml = await GetStringAsync("query/apps", cancellationToken).ConfigureAwait(false);
        var doc = XDocument.Parse(xml);

        return doc.Root?
                   .Elements("app")
                   .Select(e => new RokuApp(
                       id:   e.Attribute("id")?.Value ?? string.Empty,
                       name: e.Value))
                   .Where(a => !string.IsNullOrEmpty(a.Id))
                   .ToList<IStreamingApp>()
               ?? [];
    }

    /// <inheritdoc />
    public async Task<IStreamingApp?> GetActiveAppAsync(CancellationToken cancellationToken = default)
    {
        var xml = await GetStringAsync("query/active-app", cancellationToken).ConfigureAwait(false);
        var doc = XDocument.Parse(xml);

        var appElement = doc.Root?.Element("app");
        if (appElement is null)
            return null;

        var id = appElement.Attribute("id")?.Value;

        // When the home screen is active Roku returns an element with no id attribute.
        if (string.IsNullOrEmpty(id))
            return null;

        return new RokuApp(id, appElement.Value);
    }

    // ── Disposal ───────────────────────────────────────────────────────────────

    public ValueTask DisposeAsync()
    {
        if (_ownsHttpClient)
        {
            _http.Dispose();
            _ownsHttpClient = false;
        }
        return ValueTask.CompletedTask;
    }

    // ── Private helpers ────────────────────────────────────────────────────────

    private Task PostAsync(string relativeUrl, CancellationToken cancellationToken) =>
        _http.PostAsync(relativeUrl, content: null, cancellationToken);

    private Task<string> GetStringAsync(string relativeUrl, CancellationToken cancellationToken) =>
        _http.GetStringAsync(relativeUrl, cancellationToken);

    private static HttpClient CreateHttpClient(RokuDeviceInfo deviceInfo) =>
        new() { BaseAddress = new Uri($"http://{deviceInfo.IpAddress}:8060/") };
}
