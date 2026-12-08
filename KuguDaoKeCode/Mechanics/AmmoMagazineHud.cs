using System;
using System.Collections.Generic;
using Godot;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

/// <summary>
/// 六格弹仓的战斗 HUD。挂载在 NCombatUi.EnergyCounterContainer 下方，
/// 直接订阅弹仓数据变化，不依赖遗物计数器。
/// </summary>
public partial class AmmoMagazineHud : Control
{
    private readonly AmmoMagazine _magazine;
    private readonly List<PanelContainer> _slots = [];
    private HBoxContainer? _row;

    public AmmoMagazineHud(AmmoMagazine magazine)
    {
        _magazine = magazine ?? throw new ArgumentNullException(nameof(magazine));
        Name = "KuguDaoKeMagazineHud";
        MouseFilter = MouseFilterEnum.Ignore;
        // EnergyCounterContainer is a plain Control, so assign both its minimum and actual size explicitly.
        CustomMinimumSize = new Vector2(AmmoMagazine.DefaultCapacity * 27f + (AmmoMagazine.DefaultCapacity - 1) * 4f, 27f);
        Size = CustomMinimumSize;
    }

    public override void _Ready()
    {
        _row = new HBoxContainer
        {
            Name = "MagazineSlots",
            Position = new Vector2(0f, -34f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        _row.AddThemeConstantOverride("separation", 4);
        AddChild(_row);

        _magazine.Changed += Refresh;
        Refresh();
    }

    public override void _ExitTree()
    {
        _magazine.Changed -= Refresh;
    }

    public static void RemoveFrom(Control? parent)
    {
        if (parent == null || !GodotObject.IsInstanceValid(parent))
            return;

        var existing = parent.GetNodeOrNull<AmmoMagazineHud>("KuguDaoKeMagazineHud");
        if (existing == null)
            return;

        parent.RemoveChild(existing);
        existing.QueueFree();
    }

    private void Refresh()
    {
        if (_row == null || !GodotObject.IsInstanceValid(_row))
            return;

        int capacity = Math.Max(1, _magazine.Capacity);
        if (_slots.Count != capacity)
            RebuildSlots(capacity);

        var ammo = _magazine.Slots;
        for (int i = 0; i < _slots.Count; i++)
        {
            bool loaded = i < ammo.Count;
            AmmoType type = loaded ? ammo[i] : AmmoType.Metal;
            var panel = _slots[i];
            var label = panel.GetNode<Label>("Bullet");

            label.Text = loaded ? "●" : (i + 1).ToString();
            label.AddThemeColorOverride("font_color", loaded ? AmmoColor(type) : new Color(0.58f, 0.55f, 0.51f));
            label.AddThemeFontSizeOverride("font_size", loaded ? 17 : 11);

            var style = (StyleBoxFlat)panel.GetThemeStylebox("panel").Duplicate();
            style.BorderColor = loaded ? AmmoColor(type).Darkened(0.15f) : new Color(0.38f, 0.36f, 0.34f, 0.9f);
            style.BgColor = loaded ? new Color(0.10f, 0.085f, 0.075f, 0.96f) : new Color(0.055f, 0.05f, 0.048f, 0.82f);
            panel.AddThemeStyleboxOverride("panel", style);
            panel.TooltipText = loaded
                ? $"弹仓第 {i + 1} 位：{AmmoName(type)}"
                : $"弹仓第 {i + 1} 位：空";
        }

        _row.CustomMinimumSize = new Vector2(capacity * 27f + Math.Max(0, capacity - 1) * 4f, 27f);
        _row.Size = _row.CustomMinimumSize;
        CustomMinimumSize = _row.CustomMinimumSize;
        Size = CustomMinimumSize;
    }

    private void RebuildSlots(int capacity)
    {
        if (_row == null)
            return;

        foreach (var old in _slots)
        {
            _row.RemoveChild(old);
            old.QueueFree();
        }
        _slots.Clear();

        for (int i = 0; i < capacity; i++)
        {
            var style = new StyleBoxFlat
            {
                BgColor = new Color(0.055f, 0.05f, 0.048f, 0.82f),
                BorderColor = new Color(0.38f, 0.36f, 0.34f, 0.9f),
                BorderWidthLeft = 1,
                BorderWidthTop = 1,
                BorderWidthRight = 1,
                BorderWidthBottom = 1,
                CornerRadiusTopLeft = 4,
                CornerRadiusTopRight = 4,
                CornerRadiusBottomLeft = 4,
                CornerRadiusBottomRight = 4
            };

            var panel = new PanelContainer
            {
                Name = $"Slot{i + 1}",
                CustomMinimumSize = new Vector2(27f, 27f),
                MouseFilter = MouseFilterEnum.Ignore
            };
            panel.AddThemeStyleboxOverride("panel", style);

            var label = new Label
            {
                Name = "Bullet",
                Text = (i + 1).ToString(),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore
            };
            label.AddThemeColorOverride("font_color", new Color(0.58f, 0.55f, 0.51f));
            label.AddThemeFontSizeOverride("font_size", 11);
            panel.AddChild(label);

            _row.AddChild(panel);
            _slots.Add(panel);
        }
    }

    private static Color AmmoColor(AmmoType ammo) => ammo switch
    {
        AmmoType.Metal => new Color("#e1d6c2"),
        AmmoType.Fire => new Color("#ff754d"),
        AmmoType.Ice => new Color("#79d9f4"),
        AmmoType.Piercing => new Color("#e4c66f"),
        AmmoType.Shotgun => new Color("#c4a69a"),
        AmmoType.Magic => new Color("#c49aff"),
        _ => Colors.White
    };

    private static string AmmoName(AmmoType ammo) => ammo switch
    {
        AmmoType.Metal => "金属弹",
        AmmoType.Fire => "燃烧弹",
        AmmoType.Ice => "冰霜弹",
        AmmoType.Piercing => "穿甲弹",
        AmmoType.Shotgun => "霰弹",
        AmmoType.Magic => "魔弹",
        _ => "未知弹药"
    };
}
