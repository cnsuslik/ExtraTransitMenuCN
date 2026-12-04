using Dalamud.Game.NativeWrapper;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ExtraTransitMenu;

public readonly record struct WorldTravelRect(float X, float Y, float Width, float Height);

public static class WorldTravelAccess
{
    public const string AddonName = "WorldTravelSelect";

    public static AtkUnitBasePtr GetAddon(IGameGui gameGui)
        => gameGui.GetAddonByName(AddonName, 1);

    public static unsafe AtkComponentTreeList* FindTree(IGameGui gameGui)
    {
        var addon = GetAddon(gameGui);
        if (addon.IsNull)
        {
            return null;
        }

        var unit = (AtkUnitBase*)addon.Address;
        if (unit == null)
        {
            return null;
        }

        var manager = &unit->UldManager;
        for (var i = 0; i < manager->NodeListCount; i++)
        {
            var node = manager->NodeList[i];
            if (node is null || (ushort)node->Type != 1024)
            {
                continue;
            }

            return (AtkComponentTreeList*)((AtkComponentNode*)node)->Component;
        }

        return null;
    }

    public static unsafe bool TryGetListRect(
        IGameGui gameGui,
        float offsetX,
        float offsetY,
        out WorldTravelRect rect)
    {
        rect = default;
        var addon = GetAddon(gameGui);
        if (addon.IsNull || !addon.IsVisible || !addon.IsReady)
        {
            return false;
        }

        var unit = (AtkUnitBase*)addon.Address;
        if (unit == null)
        {
            return false;
        }

        var manager = &unit->UldManager;
        for (var i = 0; i < manager->NodeListCount; i++)
        {
            var node = manager->NodeList[i];
            if (node is null || (ushort)node->Type != 1024)
            {
                continue;
            }

            // ScreenX/ScreenY are already in screen space and Width/Height match
            // the native list bounds. Multiplying by scale here made the overlay
            // shorter and shifted it left.
            // Hang the overlay to the left of the native window instead of
            // covering it. The native window's visible left border sits 55px
            // to the right of AtkUnitBase.X, so add that inset before putting
            // the overlay's right edge against it.
            var componentNode = (AtkComponentNode*)node;
            var tree = (AtkComponentTreeList*)componentNode->Component;
            if (tree is null || tree->ItemCount < 2)
            {
                return false;
            }

            const float nativeWindowInset = 55f;
            var width = Math.Max(180f, node->Width);
            rect = new WorldTravelRect(
                addon.X + nativeWindowInset + offsetX - width,
                node->ScreenY + offsetY,
                width,
                node->Height);
            return true;
        }

        return false;
    }

    public static unsafe bool Select(IGameGui gameGui, int itemIndex)
    {
        var addon = GetAddon(gameGui);
        if (addon.IsNull || !addon.IsReady)
        {
            return false;
        }

        var tree = FindTree(gameGui);
        if (tree is null || itemIndex < 0 || itemIndex >= tree->ItemCount)
        {
            return false;
        }

        // The first click after opening can otherwise be consumed while the
        // native addon is still taking focus.
        addon.Focus();
        tree->DispatchItemEvent(itemIndex, AtkEventType.ListItemClick);
        return true;
    }
}
