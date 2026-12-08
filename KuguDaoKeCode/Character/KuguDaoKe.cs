using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using KuguDaoKe.KuguDaoKeCode.Cards;
using KuguDaoKe.KuguDaoKeCode.Relics;

namespace KuguDaoKe.KuguDaoKeCode.Character;

public class KuguDaoKe : PlaceholderCharacterModel
{
    public const string CharacterId = "KuguDaoKe";
    public static readonly Color CharacterColor = new("8b2635");

    public override Color NameColor => CharacterColor;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 75;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<KuguDaoKeStrike>(),
        ModelDb.Card<KuguDaoKeStrike>(),
        ModelDb.Card<KuguDaoKeStrike>(),
        ModelDb.Card<KuguDaoKeStrike>(),
        ModelDb.Card<KuguDaoKeDefend>(),
        ModelDb.Card<KuguDaoKeDefend>(),
        ModelDb.Card<KuguDaoKeDefend>(),
        ModelDb.Card<KuguDaoKeDefend>(),
        ModelDb.Card<FocusedFire>(),
        ModelDb.Card<Reload>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<CowboyRevolver>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<KuguDaoKeCardPool>();
    // Temporary fallback: the custom relic pool is still being populated. Reuse Ironclad's pool so Neow and relic rewards are not empty.
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<IroncladRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<KuguDaoKePotionPool>();
}
