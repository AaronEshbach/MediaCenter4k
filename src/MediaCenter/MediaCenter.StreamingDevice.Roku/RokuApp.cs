using MediaCenter.Abstractions;

namespace MediaCenter.StreamingDevice.Roku;

internal sealed class RokuApp : IStreamingApp
{
    internal RokuApp(string id, string name)
    {
        Id = id;
        Name = name;
    }

    public string Id { get; }
    public string Name { get; }

    public override string ToString() => $"{Name} ({Id})";
}
