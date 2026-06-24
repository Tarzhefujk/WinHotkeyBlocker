using System.Text.Json.Serialization;

namespace WinHotkeyBlocker;

public sealed class AppSettings
{
    public bool HookEnabled { get; set; } = true;

    [JsonInclude]
    public HashSet<string> DisabledShortcutIds { get; private set; } = new(StringComparer.OrdinalIgnoreCase);
}
