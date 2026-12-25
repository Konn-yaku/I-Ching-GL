using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using IChingGL.Fix.Core;

namespace IChingGL.Fix;

internal sealed class ConfigWindow : Window
{
    private readonly PluginConfiguration config;
    private readonly SettingsStore store;

    public ConfigWindow(PluginConfiguration config, SettingsStore store)
        : base("I-Ching-GL Fix##IChingGLFix")
    {
        this.config = config;
        this.store = store;

        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(440f, 330f),
            MaximumSize = new Vector2(680f, 520f),
        };
    }

    public override void Draw()
    {
        ImGui.Text("I-Ching-GL Fix");
        ImGui.TextDisabled("只包含技能距离与移动读条两个模块的实验版本。");
        ImGui.Separator();

        bool actionRangeEnabled = config.ActionRangeEnabled;
        if (ImGui.Checkbox("启用技能距离", ref actionRangeEnabled))
        {
            config.ActionRangeEnabled = actionRangeEnabled;
            store.Save(config);
        }

        float actionRangeBonus = config.ActionRangeBonus;
        ImGui.SliderFloat("技能距离额外值 (y)", ref actionRangeBonus, 0f, 5f, "%.1f");
        config.ActionRangeBonus = actionRangeBonus;

        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            store.Save(config);
        }

        ImGui.SetNextItemWidth(140f);
        float actionRangeInput = config.ActionRangeBonus;
        if (ImGui.InputFloat("直接输入技能距离 (y)##ActionRangeBonusInput", ref actionRangeInput, 0.1f, 1f, "%.2f"))
        {
            config.ActionRangeBonus = actionRangeInput;
        }

        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            store.Save(config);
        }

        ImGui.Indent();
        ImGui.TextDisabled("0–3 按设置值生效；大于 3 时封顶为 +3。输入后按 Enter 或点击别处提交。");
        ImGui.Unindent();
        ImGui.Separator();

        bool movingCastEnabled = config.MovingCastEnabled;
        if (ImGui.Checkbox("启用移动读条", ref movingCastEnabled))
        {
            config.MovingCastEnabled = movingCastEnabled;
            store.Save(config);
        }

        float movingCastWindow = config.MovingCastWindow;
        ImGui.SliderFloat("读条剩余时间窗口 (秒)", ref movingCastWindow, 0.05f, 3f, "%.2f");
        config.MovingCastWindow = movingCastWindow;

        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            store.Save(config);
        }

        ImGui.SetNextItemWidth(140f);
        float movingCastWindowInput = config.MovingCastWindow;
        if (ImGui.InputFloat("直接输入窗口 (秒)##MovingCastWindowInput", ref movingCastWindowInput, 0.05f, 0.25f, "%.2f"))
        {
            config.MovingCastWindow = movingCastWindowInput;
        }

        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            store.Save(config);
        }

        ImGui.Indent();
        ImGui.TextWrapped("读条尾段移动时暂时不向服务器发送位置包；读条结束后恢复发送，并短暂排队动作请求。");
        ImGui.Unindent();
        ImGui.Separator();
        ImGui.TextDisabled($"设置版本: {config.Version} / {UserSettingsData.CurrentVersion}");
        ImGui.TextDisabled("设置会在修改时立即保存，重启游戏后仍生效。");
    }

    public override void OnClose()
    {
        store.Save(config);
    }
}
