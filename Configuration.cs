using Dalamud.Configuration;

namespace ExtraTransitMenu;

[Serializable]
public sealed class CustomPreset
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Name { get; set; } = "自定义预设";

    public List<string> Servers { get; set; } = [];
}

[Serializable]
public sealed class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;

    public bool OverlayEnabled { get; set; }

    /// <summary>User correction on top of the fixed 55px native-window inset.</summary>
    public float OffsetX { get; set; }

    public float OffsetY { get; set; }

    public bool ShowDefaultPresets { get; set; } = true;

    public List<CustomPreset> CustomPresets { get; set; } = [];

    public string SelectedPresetId { get; set; } = "default:niaoye";
}
