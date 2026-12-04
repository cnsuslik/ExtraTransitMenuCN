using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Plugin.Services;

namespace ExtraTransitMenu;

/// <summary>
/// Side panel for the native WorldTravelSelect server list. It renders the
/// selected preset's servers and dispatches the original native item click.
/// </summary>
public sealed class TransitOverlay
{
    private static readonly Vector4 WindowBackground = new(0.09f, 0.095f, 0.11f, 0.98f);
    private static readonly Vector4 Muted = new(0.65f, 0.67f, 0.71f, 1f);

    private readonly IGameGui gameGui;
    private readonly IPlayerState playerState;
    private readonly Configuration config;
    private readonly Action save;
    private readonly PluginLog log;
    private WorldTravelRect lastRect;
    private nint focusedAddon;

    public TransitOverlay(
        IGameGui gameGui,
        IPlayerState playerState,
        Configuration config,
        Action save,
        PluginLog log)
    {
        this.gameGui = gameGui;
        this.playerState = playerState;
        this.config = config;
        this.save = save;
        this.log = log;
    }

    public bool Enabled
    {
        get => this.config.OverlayEnabled;
        set => this.config.OverlayEnabled = value;
    }

    public void Draw()
    {
        if (!this.config.OverlayEnabled
            || !WorldTravelAccess.TryGetListRect(
                this.gameGui,
                this.config.OffsetX,
                this.config.OffsetY,
                out var rect))
        {
            this.focusedAddon = 0;
            return;
        }

        if (rect.Width < 80 || rect.Height < 80)
        {
            return;
        }

        var addon = WorldTravelAccess.GetAddon(this.gameGui);
        if (!addon.IsNull && addon.Address != this.focusedAddon)
        {
            addon.Focus();
            this.focusedAddon = addon.Address;
            this.log.Write($"OVERLAY focus addon=0x{addon.Address.ToInt64():X}");
        }

        if (rect != this.lastRect)
        {
            this.lastRect = rect;
            this.log.Write($"OVERLAY rect x={rect.X:F1} y={rect.Y:F1} w={rect.Width:F1} h={rect.Height:F1}");
        }

        var presets = TransitPresetCatalog.Build(this.config);
        if (presets.Count == 0)
        {
            return;
        }

        var preset = TransitPresetCatalog.Find(this.config, this.config.SelectedPresetId)
            ?? presets[0];
        if (!string.Equals(preset.Id, this.config.SelectedPresetId, StringComparison.Ordinal))
        {
            this.config.SelectedPresetId = preset.Id;
            this.save();
        }

        ImGui.SetNextWindowPos(new Vector2(rect.X, rect.Y), ImGuiCond.Always);
        ImGui.SetNextWindowSize(new Vector2(rect.Width, rect.Height), ImGuiCond.Always);
        ImGui.PushStyleColor(ImGuiCol.WindowBg, WindowBackground);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(4, 3));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 2);

        const ImGuiWindowFlags flags =
            ImGuiWindowFlags.NoTitleBar
            | ImGuiWindowFlags.NoResize
            | ImGuiWindowFlags.NoMove
            | ImGuiWindowFlags.NoSavedSettings
            | ImGuiWindowFlags.NoScrollbar
            | ImGuiWindowFlags.NoScrollWithMouse
            | ImGuiWindowFlags.NoCollapse
            | ImGuiWindowFlags.NoFocusOnAppearing;

        if (ImGui.Begin("##ExtraTransitMenuOverlay", flags))
        {
            this.DrawPresetSelector(presets, preset);
            ImGui.Separator();
            this.DrawServers(preset);
        }

        ImGui.End();
        ImGui.PopStyleVar(2);
        ImGui.PopStyleColor();
    }

    private void DrawPresetSelector(
        IReadOnlyList<TransitPreset> presets,
        TransitPreset preset)
    {
        if (ImGui.Button($"{preset.Name}  ▼", new Vector2(-1, 22)))
        {
            ImGui.OpenPopup("##etm_presets");
        }

        if (!ImGui.BeginPopup("##etm_presets"))
        {
            return;
        }

        var height = Math.Min(300f, Math.Max(24f, presets.Count * 22f + 8f));
        ImGui.BeginChild("##etm_preset_scroll", new Vector2(220, height), true);
        foreach (var item in presets)
        {
            if (ImGui.Selectable($"{item.Name}##{item.Id}", item.Id == preset.Id))
            {
                this.config.SelectedPresetId = item.Id;
                this.save();
                this.log.Write($"OVERLAY preset={item.Name}");
                ImGui.CloseCurrentPopup();
            }
        }

        ImGui.EndChild();
        ImGui.EndPopup();
    }

    private void DrawServers(TransitPreset preset)
    {
        var homeWorld = this.GetHomeWorld();
        var currentWorld = this.GetCurrentWorld();

        var footerHeight = ImGui.GetTextLineHeightWithSpacing() + 4;
        var listHeight = Math.Max(60f, ImGui.GetContentRegionAvail().Y - footerHeight);
        ImGui.BeginChild("##etm_server_scroll", new Vector2(0, listHeight), true);

        foreach (var server in preset.Servers)
        {
            var itemIndex = CnServerCatalog.GameWorldOrder
                .Select((name, index) => new { name, index })
                .FirstOrDefault(pair => string.Equals(pair.name, server, StringComparison.Ordinal))
                ?.index + 1;

            if (itemIndex is null or < 1)
            {
                ImGui.TextDisabled(server);
                continue;
            }

            var suffix = string.Empty;
            if (string.Equals(server, homeWorld, StringComparison.Ordinal))
            {
                suffix += "  [原始]";
            }

            if (string.Equals(server, currentWorld, StringComparison.Ordinal))
            {
                suffix += "  [当前]";
            }

            if (ImGui.Selectable($"{server}{suffix}", false))
            {
                var ok = WorldTravelAccess.Select(this.gameGui, itemIndex.Value);
                this.log.Write(
                    $"OVERLAY select server={server} index={itemIndex.Value} preset={preset.Name} ok={ok}");
            }
        }

        if (preset.Servers.Count == 0)
        {
            ImGui.TextDisabled("这个预设没有服务器。");
        }

        ImGui.EndChild();
        ImGui.TextColored(Muted, "ExtraTransitMenu");
    }

    private string GetHomeWorld()
    {
        try
        {
            return this.playerState.IsLoaded
                ? this.playerState.HomeWorld.Value.Name.ToString()
                : string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private string GetCurrentWorld()
    {
        try
        {
            return this.playerState.IsLoaded
                ? this.playerState.CurrentWorld.Value.Name.ToString()
                : string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }
}
