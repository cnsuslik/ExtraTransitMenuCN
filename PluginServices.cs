using Dalamud.IoC;
using Dalamud.Plugin.Services;

namespace ExtraTransitMenu;

public sealed class PluginServices
{
    [PluginService]
    public IGameGui GameGui { get; init; } = null!;

    [PluginService]
    public IPlayerState PlayerState { get; init; } = null!;

    [PluginService]
    public IAddonLifecycle AddonLifecycle { get; init; } = null!;

    [PluginService]
    public ICommandManager CommandManager { get; init; } = null!;

    [PluginService]
    public IChatGui ChatGui { get; init; } = null!;

    [PluginService]
    public IPluginLog Log { get; init; } = null!;
}
