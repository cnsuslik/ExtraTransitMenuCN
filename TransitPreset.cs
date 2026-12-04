namespace ExtraTransitMenu;

public sealed record TransitPreset(
    string Id,
    string Name,
    IReadOnlyList<string> Servers,
    bool IsDefault);

public static class TransitPresetCatalog
{
    public const string DefaultPrefix = "default:";

    public static IReadOnlyList<TransitPreset> Build(Configuration config)
    {
        var presets = new List<TransitPreset>();

        // Defaults are kept visible if there is no custom preset, even if the
        // config was left in an invalid state by an older build.
        if (config.ShowDefaultPresets || config.CustomPresets.Count == 0)
        {
            foreach (var region in CnServerCatalog.Regions)
            {
                presets.Add(new TransitPreset(
                    DefaultPrefix + region.Key,
                    "原" + region.DisplayName,
                    region.Servers,
                    true));
            }
        }

        foreach (var custom in config.CustomPresets)
        {
            var servers = CnServerCatalog.GameWorldOrder
                .Where(server => custom.Servers.Any(selected =>
                    string.Equals(selected, server, StringComparison.Ordinal)))
                .ToArray();
            presets.Add(new TransitPreset(
                "custom:" + custom.Id,
                string.IsNullOrWhiteSpace(custom.Name) ? "自定义预设" : custom.Name.Trim(),
                servers,
                false));
        }

        return presets;
    }

    public static TransitPreset? Find(Configuration config, string? id)
        => Build(config).FirstOrDefault(preset =>
            string.Equals(preset.Id, id, StringComparison.Ordinal));
}
