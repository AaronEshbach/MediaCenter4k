namespace MediaCenter.StreamingDevice.Roku;

/// <summary>
/// Well-known key names accepted by the Roku ECP keypress/keydown/keyup endpoints.
/// </summary>
public static class RokuKey
{
    // ── Navigation ─────────────────────────────────────────────────────────────
    public const string Home          = "Home";
    public const string Back          = "Back";
    public const string Select        = "Select";
    public const string Up            = "Up";
    public const string Down          = "Down";
    public const string Left          = "Left";
    public const string Right         = "Right";

    // ── Media playback ─────────────────────────────────────────────────────────
    public const string Play          = "Play";
    public const string Pause         = "Play";   // ECP reuses "Play" to toggle
    public const string Rewind        = "Rev";
    public const string FastForward   = "Fwd";
    public const string InstantReplay = "InstantReplay";

    // ── Volume ─────────────────────────────────────────────────────────────────
    public const string VolumeUp      = "VolumeUp";
    public const string VolumeDown    = "VolumeDown";
    public const string VolumeMute    = "VolumeMute";

    // ── Power (Roku TV / newer sticks) ─────────────────────────────────────────
    public const string PowerOn       = "PowerOn";
    public const string PowerOff      = "PowerOff";

    // ── TV tuner / inputs ──────────────────────────────────────────────────────
    public const string ChannelUp     = "ChannelUp";
    public const string ChannelDown   = "ChannelDown";
    public const string InputTuner    = "InputTuner";
    public const string InputHdmi1    = "InputHDMI1";
    public const string InputHdmi2    = "InputHDMI2";
    public const string InputHdmi3    = "InputHDMI3";
    public const string InputHdmi4    = "InputHDMI4";
    public const string InputAv1      = "InputAV1";

    // ── Misc ───────────────────────────────────────────────────────────────────
    public const string Info          = "Info";
    public const string Search        = "Search";
    public const string Backspace     = "Backspace";
    public const string Enter         = "Enter";

    /// <summary>
    /// Returns the ECP key name for a printable character (e.g. 'a' → "Lit_a").
    /// Use this to type text via sequential key presses.
    /// </summary>
    public static string Literal(char character) => $"Lit_{Uri.EscapeDataString(character.ToString())}";
}
