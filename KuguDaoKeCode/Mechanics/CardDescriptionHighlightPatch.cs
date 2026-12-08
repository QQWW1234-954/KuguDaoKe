using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Keywords;
using KuguDaoKe.KuguDaoKeCode.Cards;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

/// <summary>
/// 将角色卡文档中加粗的描述文字转换为黄色 BBCode，并根据描述内容把自定义关键词
/// 加入 CardModel.Keywords。这样关键词提示由游戏原生 HoverTips 系统显示。
/// </summary>
[HarmonyPatch]
internal static class CardDescriptionHighlightPatch
{
    private static readonly Dictionary<string, string[]> BoldTerms = new(System.StringComparer.Ordinal)
    {
        ["FocusedFire"] = ["击发", "易损"],
        ["KuguDaoKeDefend"] = ["格挡"],
        ["Reload"] = ["装填", "金属弹", "手牌"],
        ["AimCalibration"] = ["临时力量", "子弹", "弹仓"],
        ["GunButtSwing"] = ["命中要害", "灵巧"],
        ["VultureScavenge"] = ["命中要害", "消耗", "手牌", "能量", "醉酒"],
        ["Intimidation"] = ["易损", "易伤"],
        ["Intoxication"] = ["抽牌堆", "醉酒", "手牌"],
        ["Barrage"] = ["击发●●", "击发", "子弹", "能量"],
        ["StartledBird"] = ["退膛●●", "退膛", "子弹"],
        ["Roulette"] = ["命中要害"],
        ["FlowingBulletDance"] = ["击发●", "击发", "灵巧"],
        ["BulletRain"] = ["退膛●●", "金属弹", "退膛"],
        ["Bombardment"] = ["击发●●", "命中要害", "击发", "灵巧", "活力"],
        ["SlightChange"] = ["常规子弹", "易损", "子弹", "弹仓"],
        ["PreloadMetal"] = ["装填", "金属弹", "消耗"],
        ["PreloadFire"] = ["装填", "燃烧弹", "消耗"],
        ["PreloadIce"] = ["装填", "冰霜弹", "消耗"],
        ["PreloadPiercing"] = ["装填", "穿甲弹", "消耗"],
        ["MistThoughts"] = ["醉酒"],
        ["Scorn"] = ["易伤", "消耗", "灵巧", "易损", "活力"],
        ["HaveBackup"] = ["退膛", "弹仓", "子弹", "装填", "消耗"],
        ["Cheater"] = ["抽牌堆", "保留"],
        ["HiddenEquipment"] = ["金属弹", "退膛●", "退膛", "装填", "格挡"],
        ["MuddyDrunk"] = ["抽牌堆", "弃牌堆", "醉酒", "格挡"],
        ["OpenMagazine"] = ["命中要害", "子弹", "弹仓"],
        ["StormApproaches"] = ["力量", "活力"],
        ["Pickpocket"] = ["常规增益", "命中要害", "活力", "灵巧"],
        ["DrunkenFist"] = ["醉酒"],
        ["Fireworks"] = ["易损"],
        ["DesertMarch"] = ["击发"],
        ["ReadyAndWaiting"] = ["命中要害", "金属弹", "击发●", "击发", "装填"],
        ["Spark"] = ["格挡", "灵巧", "活力"],
        ["LifeOnTheLine"] = ["击发", "装填"],
        ["OldTrick"] = ["抽牌堆", "虚无", "消耗", "手牌"],
        ["FireWalking"] = ["灵巧", "活力"],
        ["BorrowWine"] = ["备弹牌", "消耗", "醉酒", "手牌"],
        ["Arsenal"] = ["力量", "装弹", "装填", "燃烧弹", "冰霜弹", "穿甲弹", "消耗"],
        ["CoverPenetration"] = ["命中要害", "击发●", "击发", "格挡"],
        ["DeathPenetration"] = ["格挡"],
        ["WildDance"] = ["退膛", "子弹", "灵巧", "弹仓"],
        ["Drunk"] = ["不能被打出", "醉酒", "临时易损"],
        ["Tipsy"] = ["不能被打出", "手牌", "微醺", "醉酒"]
    };

    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(
            typeof(CardModel),
            nameof(CardModel.GetDescriptionForPile),
            [typeof(PileType), typeof(Creature)])!;
    }

    [HarmonyPostfix]
    private static void Postfix(CardModel __instance, ref string __result)
    {
        Apply(__instance, ref __result);
    }

    internal static IEnumerable<CardKeyword> GetCanonicalKeywords(CardModel card)
    {
        if (!BoldTerms.TryGetValue(card.GetType().Name, out var terms))
            return [];

        return terms
            .Where(KuguDaoKeKeywordRegistry.KeywordIds.ContainsKey)
            .Select(term => KuguDaoKeKeywordRegistry.KeywordIds[term].GetModCardKeyword())
            .Distinct();
    }

    internal static IEnumerable<IHoverTip> GetExtraHoverTips(CardModel card)
    {
        if (!BoldTerms.TryGetValue(card.GetType().Name, out var terms))
            return [];

        var tips = new List<IHoverTip>();
        if (terms.Contains("易损"))
            tips.Add(HoverTipFactory.FromPower<VulnerablePower>());
        if (terms.Contains("易伤") || terms.Contains("虚弱"))
            tips.Add(HoverTipFactory.FromPower<WeakPower>());
        if (terms.Contains("力量"))
            tips.Add(HoverTipFactory.FromPower<StrengthPower>());

        return tips;
    }

    internal static void Apply(CardModel card, ref string description)
    {
        if (card is not KuguDaoKeCard)
            return;

        if (!BoldTerms.TryGetValue(card.GetType().Name, out var terms))
            return;

        string source = description;
        string[] matches = terms
            .Where(term => !string.IsNullOrEmpty(term) && source.Contains(term, System.StringComparison.Ordinal))
            .Distinct(System.StringComparer.Ordinal)
            .OrderByDescending(term => term.Length)
            .ToArray();

        if (matches.Length == 0)
            return;

        string pattern = string.Join("|", matches.Select(Regex.Escape));
        description = Regex.Replace(
            description,
            pattern,
            match => $"[color=yellow]{match.Value}[/color]",
            RegexOptions.CultureInvariant);
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.GetDescriptionForUpgradePreview))]
internal static class CardUpgradeDescriptionHighlightPatch
{
    [HarmonyPostfix]
    private static void Postfix(CardModel __instance, ref string __result)
    {
        CardDescriptionHighlightPatch.Apply(__instance, ref __result);
    }
}
