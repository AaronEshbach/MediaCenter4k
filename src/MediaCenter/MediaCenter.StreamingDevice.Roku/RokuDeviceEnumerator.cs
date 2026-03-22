using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using MediaCenter.Abstractions;

namespace MediaCenter.StreamingDevice.Roku;

/// <summary>
/// Discovers Roku devices on the local network using SSDP multicast
/// (ST: roku:ecp, multicast 239.255.255.250:1900).
/// </summary>
public sealed class RokuDeviceEnumerator : IStreamingDeviceEnumerator
{
    private static readonly IPEndPoint SsdpMulticast = new(IPAddress.Parse("239.255.255.250"), 1900);
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(3);

    private static readonly string MSearchMessage =
        "M-SEARCH * HTTP/1.1\r\n" +
        "Host: 239.255.255.250:1900\r\n" +
        "Man: \"ssdp:discover\"\r\n" +
        "ST: roku:ecp\r\n" +
        "\r\n";

    private readonly TimeSpan _timeout;

    public RokuDeviceEnumerator(TimeSpan timeout = default)
    {
        _timeout = timeout == default ? DefaultTimeout : timeout;
    }

    public async Task<IReadOnlyList<IStreamingDeviceInfo>> EnumerateDevicesAsync(
        CancellationToken cancellationToken = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(_timeout);

        var discovered = new Dictionary<string, RokuDeviceInfo>(StringComparer.OrdinalIgnoreCase);

        using var udp = new UdpClient();
        udp.EnableBroadcast = true;
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);

        var payload = Encoding.ASCII.GetBytes(MSearchMessage);
        await udp.SendAsync(payload, payload.Length, SsdpMulticast).ConfigureAwait(false);

        try
        {
            while (true)
            {
                var result = await udp.ReceiveAsync(cts.Token).ConfigureAwait(false);
                var response = Encoding.ASCII.GetString(result.Buffer);

                if (!IsSsdpRokuResponse(response))
                    continue;

                var ip = result.RemoteEndPoint.Address.ToString();
                var usn = ExtractHeader(response, "USN") ?? ip;

                // USN typically looks like: uuid:roku:ecp:SERIALNUMBER
                var id = usn.Contains(':') ? usn.Split(':')[^1] : usn;

                if (!discovered.ContainsKey(ip))
                {
                    // Fetch the friendly device name from the ECP device-info endpoint.
                    // Fall back to the model info embedded in the Server header if unavailable.
                    var name = await TryGetDeviceNameAsync(ip, cts.Token).ConfigureAwait(false)
                               ?? ExtractHeader(response, "Server")
                               ?? $"Roku ({ip})";

                    discovered[ip] = new RokuDeviceInfo(id, name, ip);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Timeout elapsed — this is the normal exit path.
        }

        return discovered.Values.ToList();
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private static bool IsSsdpRokuResponse(string response) =>
        response.StartsWith("HTTP/", StringComparison.OrdinalIgnoreCase) &&
        response.Contains("roku:ecp", StringComparison.OrdinalIgnoreCase);

    private static string? ExtractHeader(string response, string headerName)
    {
        var match = Regex.Match(response,
            $@"^{Regex.Escape(headerName)}:\s*(.+)$",
            RegexOptions.Multiline | RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[1].Value.Trim() : null;
    }

    private static async Task<string?> TryGetDeviceNameAsync(string ip, CancellationToken cancellationToken)
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            var xml = await http.GetStringAsync($"http://{ip}:8060/query/device-info", cancellationToken)
                                .ConfigureAwait(false);

            var doc = System.Xml.Linq.XDocument.Parse(xml);
            return doc.Root?.Element("friendly-device-name")?.Value
                ?? doc.Root?.Element("model-name")?.Value;
        }
        catch
        {
            return null;
        }
    }
}
