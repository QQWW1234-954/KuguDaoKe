using System.Collections.Generic;
using STS2RitsuLib;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

/// <summary>
/// 枯骨镖客的原生卡牌关键词注册表。
/// 关键词由 RitsuLib 注册为 CardKeyword，提示框仍走游戏原生 CardModel.HoverTips 流程。
/// </summary>
public static class KuguDaoKeKeywordRegistry
{
    private static readonly string[] Stems =
    [
        "magazine",
        "firing",
        "loading",
        "ejecting",
        "critical_hit",
        "reserve_ammo",
        "metal_bullet",
        "fire_bullet",
        "ice_bullet",
        "piercing_bullet",
        "shotgun",
        "magic_bullet",
        "agility",
        "vigor",
        "drunk",
        "tipsy"
    ];

    public static readonly IReadOnlyDictionary<string, string> KeywordIds =
        new Dictionary<string, string>(System.StringComparer.Ordinal)
        {
            ["弹仓"] = "KUGUDAOKE_KEYWORD_MAGAZINE",
            ["击发"] = "KUGUDAOKE_KEYWORD_FIRING",
            ["装填"] = "KUGUDAOKE_KEYWORD_LOADING",
            ["退膛"] = "KUGUDAOKE_KEYWORD_EJECTING",
            ["命中要害"] = "KUGUDAOKE_KEYWORD_CRITICAL_HIT",
            ["备弹牌"] = "KUGUDAOKE_KEYWORD_RESERVE_AMMO",
            ["金属弹"] = "KUGUDAOKE_KEYWORD_METAL_BULLET",
            ["燃烧弹"] = "KUGUDAOKE_KEYWORD_FIRE_BULLET",
            ["冰霜弹"] = "KUGUDAOKE_KEYWORD_ICE_BULLET",
            ["穿甲弹"] = "KUGUDAOKE_KEYWORD_PIERCING_BULLET",
            ["霰弹"] = "KUGUDAOKE_KEYWORD_SHOTGUN",
            ["魔弹"] = "KUGUDAOKE_KEYWORD_MAGIC_BULLET",
            ["灵巧"] = "KUGUDAOKE_KEYWORD_AGILITY",
            ["活力"] = "KUGUDAOKE_KEYWORD_VIGOR",
            ["醉酒"] = "KUGUDAOKE_KEYWORD_DRUNK",
            ["微醺"] = "KUGUDAOKE_KEYWORD_TIPSY"
        };

    public static void Register()
    {
        var pack = RitsuLibFramework.CreateContentPack(MainFile.ModId);
        foreach (string stem in Stems)
            pack.CardKeywordOwnedByLocNamespace(stem);

        pack.Apply();
    }
}
