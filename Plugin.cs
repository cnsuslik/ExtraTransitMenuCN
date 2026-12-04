using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace ExtraTransitMenu;

public sealed class Plugin : IDalamudPlugin
{
    public const string PluginName = "Extra Transit Menu";
    public const string CommandName = "/etm";
    public const string LegacyCommandName = "/btm";

    private readonly IDalamudPluginInterface pluginInterface;
    private readonly PluginServices services;
    private readonly Configuration config;
    private readonly PluginLog log;
    private readonly TransitOverlay overlay;
    private readonly SettingsWindow settingsWindow;
    private readonly WindowSystem windowSystem = new("ExtraTransitMenu");

    public Plugin(IDalamudPluginInterface pluginInterface)
    {
        this.pluginInterface = pluginInterface;
        this.services = pluginInterface.Create<PluginServices>()
            ?? throw new InvalidOperationException("无法创建 Dalamud 服务集合。");

        this.config = pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        this.config.CustomPresets ??= [];
        if (this.config.CustomPresets.Count == 0)
        {
            this.config.ShowDefaultPresets = true;
        }

        var configDirectory = pluginInterface.GetPluginConfigDirectory();
        this.log = new PluginLog(Path.Combine(configDirectory, "extra-transit.log"));
        this.overlay = new TransitOverlay(
            this.services.GameGui,
            this.services.PlayerState,
            this.config,
            this.SaveConfig,
            this.log);
        this.settingsWindow = new SettingsWindow(this.config, this.SaveConfig);
        this.windowSystem.AddWindow(this.settingsWindow);

        this.pluginInterface.UiBuilder.Draw += this.windowSystem.Draw;
        this.pluginInterface.UiBuilder.Draw += this.overlay.Draw;
        this.pluginInterface.UiBuilder.OpenConfigUi += this.OpenWindow;
        this.pluginInterface.UiBuilder.OpenMainUi += this.OpenWindow;

        this.services.CommandManager.AddHandler(CommandName, new CommandInfo(this.OnCommand)
        {
            HelpMessage = "打开 Extra Transit Menu 设置；/etm overlay 开关额外窗口。",
            ShowInHelp = true,
        });
        this.services.CommandManager.AddHandler(LegacyCommandName, new CommandInfo(this.OnCommand)
        {
            HelpMessage = "Extra Transit Menu 旧命令别名。",
            ShowInHelp = false,
        });

        this.SaveConfig();
        this.log.Write("=== Extra Transit Menu started ===");
    }

    public string Name => PluginName;

    public void Dispose()
    {
        this.services.CommandManager.RemoveHandler(CommandName);
        this.services.CommandManager.RemoveHandler(LegacyCommandName);
        this.pluginInterface.UiBuilder.Draw -= this.windowSystem.Draw;
        this.pluginInterface.UiBuilder.Draw -= this.overlay.Draw;
        this.pluginInterface.UiBuilder.OpenConfigUi -= this.OpenWindow;
        this.pluginInterface.UiBuilder.OpenMainUi -= this.OpenWindow;
        this.windowSystem.RemoveAllWindows();
        this.log.Dispose();
    }

    private void SaveConfig() => this.pluginInterface.SavePluginConfig(this.config);

    private void OpenWindow()
    {
        this.settingsWindow.IsOpen = true;
        this.settingsWindow.BringToFront();
    }

    private void OnCommand(string command, string args)
    {
        var parts = args.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0 || parts[0].Equals("toggle", StringComparison.OrdinalIgnoreCase))
        {
            this.settingsWindow.IsOpen = !this.settingsWindow.IsOpen;
            if (this.settingsWindow.IsOpen)
            {
                this.settingsWindow.BringToFront();
            }

            return;
        }

        switch (parts[0].ToLowerInvariant())
        {
            case "open":
                this.OpenWindow();
                break;

            case "overlay":
                if (parts.Length >= 2 && parts[1].Equals("on", StringComparison.OrdinalIgnoreCase))
                {
                    this.config.OverlayEnabled = true;
                }
                else if (parts.Length >= 2 && parts[1].Equals("off", StringComparison.OrdinalIgnoreCase))
                {
                    this.config.OverlayEnabled = false;
                }
                else
                {
                    this.config.OverlayEnabled = !this.config.OverlayEnabled;
                }

                this.SaveConfig();
                this.services.ChatGui.Print($"[ETM] 额外窗口：{(this.config.OverlayEnabled ? "开" : "关")}");
                break;

            case "save":
                this.SaveConfig();
                this.services.ChatGui.Print("[ETM] 设置已保存。");
                break;

            case "help":
                this.services.ChatGui.Print(
                    "[ETM] /etm 开关设置；/etm overlay [on|off]；/etm save；/etm help。");
                break;

            default:
                this.services.ChatGui.Print("[ETM] 未知子命令，用 /etm help 查看。");
                break;
        }
    }
}
