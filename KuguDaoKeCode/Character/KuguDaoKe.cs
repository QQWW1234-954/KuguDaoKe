using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;\nusing KuguDaoKe.KuguDaoKeCode.Cards;\nusing KuguDaoKe.KuguDaoKeCode.Relics;

namespace KuguDaoKe.KuguDaoKeCode.Character;

public class KuguDaoKe : PlaceholderCharacterModel
{
    public const string CharacterId = "KuguDaoKe";
    public static readonly Color CharacterColor = new("8b2635");

    public override Color NameColor => CharacterColor;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 75;

    // 临时测试牌组。后续替换为角色卡文档中的 4 打击、4 防御、火力集中、再装填。
    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>()
    ];

    // 临时沿用原版遗物，待牛仔左轮实现后替换。
    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<CowboyRevolver>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<KuguDaoKeCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<KuguDaoKeRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<KuguDaoKePotionPool>();
}
