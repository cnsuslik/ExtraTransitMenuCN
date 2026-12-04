using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace ExtraTransitMenu;

public sealed class SettingsWindow : Window
{
    private readonly Configuration config;
    private readonly Action save;
    private readonly HashSet<string> expanded = new(StringComparer.Ordinal);
    private string pendingDelete = string.Empty;

    public SettingsWindow(Configuration config, Action save)
        : base("Extra Transit Menu 设置###ExtraTransitMenuSettings")
    {
        this.config = config;
        this.save = save;
        this.Size = new Vector2(600, 620);
        this.SizeCondition = ImGuiCond.FirstUseEver;
        this.SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(600, 460),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue),
        };

        if (this.config.CustomPresets.Count == 0)
        {
            this.config.ShowDefaultPresets = true;
        }
    }

    public override void Draw()
    {
        if (ImGui.BeginTabBar("##extra_transit_tabs"))
        {
            if (ImGui.BeginTabItem("常规###extra_transit_general"))
            {
                this.DrawGeneral();
                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem("自定义预设###extra_transit_presets"))
            {
                this.DrawPresets();
                ImGui.EndTabItem();
            }

            ImGui.EndTabBar();
        }
    }

    private void DrawGeneral()
    {
        ImGui.TextColored(new Vector4(0.95f, 0.78f, 0.35f, 1f), "额外窗口");
        ImGui.Separator();

        var enabled = this.config.OverlayEnabled;
        if (ImGui.Checkbox("启用额外窗口", ref enabled))
        {
            this.config.OverlayEnabled = enabled;
            this.save();
        }

        ImGui.TextDisabled("关闭后仍可从 /etm overlay 临时打开。");

        ImGui.Spacing();
        ImGui.TextColored(new Vector4(0.95f, 0.78f, 0.35f, 1f), "位置补正");
        ImGui.Separator();
        ImGui.TextWrapped("用 X/Y 偏移修正不同分辨率下的位置偏差。正值向右/向下。");

        var offsetX = this.config.OffsetX;
        ImGui.SetNextItemWidth(180);
        if (ImGui.InputFloat("X 偏移", ref offsetX, 1f, 5f, "%.0f"))
        {
            this.config.OffsetX = offsetX;
        }

        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            this.save();
        }

        var offsetY = this.config.OffsetY;
        ImGui.SetNextItemWidth(180);
        if (ImGui.InputFloat("Y 偏移", ref offsetY, 1f, 5f, "%.0f"))
        {
            this.config.OffsetY = offsetY;
        }

        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            this.save();
        }

        ImGui.Spacing();
        ImGui.TextColored(new Vector4(0.95f, 0.78f, 0.35f, 1f), "预设显示");
        ImGui.Separator();

        var canHideDefaults = this.config.CustomPresets.Count > 0;
        var showDefaults = this.config.ShowDefaultPresets;
        ImGui.BeginDisabled(!canHideDefaults);
        if (ImGui.Checkbox("菜单中显示四个默认大区预设", ref showDefaults))
        {
            this.config.ShowDefaultPresets = showDefaults;
            this.save();
        }

        ImGui.EndDisabled();

        if (!canHideDefaults)
        {
            ImGui.TextDisabled("自定义预设列表为空，不能关闭默认预设。");
        }
        else
        {
            ImGui.TextDisabled("关闭后，额外窗口只显示自定义预设。");
        }

        ImGui.Spacing();
        ImGui.TextColored(new Vector4(0.95f, 0.78f, 0.35f, 1f), "当前预设");
        ImGui.Separator();
        var current = TransitPresetCatalog.Find(this.config, this.config.SelectedPresetId);
        ImGui.TextUnformatted(current?.Name ?? "未选择");
    }

    private void DrawPresets()
    {
        if (ImGui.Button("+ 添加自定义预设", new Vector2(160, 0)))
        {
            this.config.CustomPresets.Add(new CustomPreset
            {
                Name = $"自定义预设 {this.config.CustomPresets.Count + 1}",
            });
            this.save();
        }

        ImGui.SameLine();
        ImGui.TextDisabled("勾选服务器后，额外窗口会按这里的顺序显示。");

        ImGui.Separator();
        ImGui.BeginChild("##custom_presets", new Vector2(0, 0), true);

        if (this.config.CustomPresets.Count == 0)
        {
            ImGui.TextDisabled("还没有自定义预设。点上面的 + 添加一个。");
        }

        for (var index = 0; index < this.config.CustomPresets.Count; index++)
        {
            var preset = this.config.CustomPresets[index];
            ImGui.PushID(preset.Id);

            var isExpanded = this.expanded.Contains(preset.Id);
            ImGui.TextUnformatted(string.IsNullOrWhiteSpace(preset.Name) ? "自定义预设" : preset.Name);
            ImGui.SameLine();
            if (ImGui.SmallButton(isExpanded ? "收起" : "展开"))
            {
                if (isExpanded)
                {
                    this.expanded.Remove(preset.Id);
                }
                else
                {
                    this.expanded.Add(preset.Id);
                }
            }

            ImGui.SameLine();
            ImGui.BeginDisabled(index == 0);
            if (ImGui.SmallButton("上移"))
            {
                (this.config.CustomPresets[index - 1], this.config.CustomPresets[index]) =
                    (this.config.CustomPresets[index], this.config.CustomPresets[index - 1]);
                this.save();
            }

            ImGui.EndDisabled();
            ImGui.SameLine();
            ImGui.BeginDisabled(index == this.config.CustomPresets.Count - 1);
            if (ImGui.SmallButton("下移"))
            {
                (this.config.CustomPresets[index + 1], this.config.CustomPresets[index]) =
                    (this.config.CustomPresets[index], this.config.CustomPresets[index + 1]);
                this.save();
            }

            ImGui.EndDisabled();
            ImGui.SameLine();
            if (ImGui.SmallButton("删除"))
            {
                this.pendingDelete = preset.Id;
            }

            if (isExpanded)
            {
                var name = preset.Name;
                ImGui.SetNextItemWidth(260);
                if (ImGui.InputText("预设名称", ref name, 64))
                {
                    preset.Name = name;
                }

                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    this.save();
                }

                ImGui.TextDisabled("勾选要显示在这个预设里的服务器（4 列 × 7 行）。");
                if (ImGui.BeginTable("##preset_servers", 4, ImGuiTableFlags.SizingStretchSame))
                {
                    for (var i = 0; i < CnServerCatalog.GameWorldOrder.Count; i++)
                    {
                        if (i % 4 == 0)
                        {
                            ImGui.TableNextRow();
                        }

                        ImGui.TableNextColumn();
                        var server = CnServerCatalog.GameWorldOrder[i];
                        var selected = preset.Servers.Any(value =>
                            string.Equals(value, server, StringComparison.Ordinal));
                        if (ImGui.Checkbox(server, ref selected))
                        {
                            if (selected)
                            {
                                preset.Servers.Add(server);
                            }
                            else
                            {
                                preset.Servers.RemoveAll(value =>
                                    string.Equals(value, server, StringComparison.Ordinal));
                            }

                            this.save();
                        }
                    }

                    ImGui.EndTable();
                }
            }

            ImGui.Separator();
            ImGui.PopID();
        }

        ImGui.EndChild();

        if (this.pendingDelete.Length > 0)
        {
            var removeIndex = this.config.CustomPresets.FindIndex(preset =>
                string.Equals(preset.Id, this.pendingDelete, StringComparison.Ordinal));
            if (removeIndex >= 0)
            {
                this.config.CustomPresets.RemoveAt(removeIndex);
                this.expanded.Remove(this.pendingDelete);
                if (this.config.CustomPresets.Count == 0)
                {
                    this.config.ShowDefaultPresets = true;
                }

                this.save();
            }

            this.pendingDelete = string.Empty;
        }
    }
}
