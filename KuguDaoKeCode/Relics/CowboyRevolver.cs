using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.Helpers;
using KuguDaoKe.KuguDaoKeCode.Character;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Relics;

[Pool(typeof(Character.KuguDaoKeRelicPool))]
public class CowboyRevolver : CustomRelicModel
{
    public CowboyRevolver() : base(false) { }

    [SavedProperty]
    public int CardRewardSets
    {
        get => _cardRewardSets;
        private set
        {
            AssertMutable();
            _cardRewardSets = value;
        }
    }

    private int _cardRewardSets;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new StringVar("Magazine", "空仓")
    ];

    private int _displayedAmmoCount;

    public override RelicRarity Rarity => RelicRarity.Starter;
    public override bool ShowCounter => true;
    public override int DisplayAmount => _displayedAmmoCount;
    public override string PackedIconPath => ImageHelper.GetImagePath("powers/missing_power.png");
    protected override string PackedIconOutlinePath => ImageHelper.GetImagePath("powers/missing_power.png");
    protected override string BigIconPath => ImageHelper.GetImagePath("powers/missing_power.png");

    public void UpdateMagazineDisplay(AmmoMagazine magazine)
    {
        var names = magazine.Slots.Select(ammo => ammo switch
        {
            AmmoType.Metal => "金属",
            AmmoType.Fire => "燃烧",
            AmmoType.Ice => "冰霜",
            AmmoType.Piercing => "穿甲",
            AmmoType.Shotgun => "霰弹",
            AmmoType.Magic => "魔弹",
            _ => "未知"
        });
        ((StringVar)DynamicVars["Magazine"]).StringValue =
            magazine.Count == 0 ? "空仓" : string.Join(" → ", names);
        _displayedAmmoCount = magazine.Count;
        InvokeDisplayAmountChanged();
    }

    public override RelicModel? GetUpgradeReplacement() =>
        ModelDb.Relic<CowboyRevolverAncient>().ToMutable();

    public override Task BeforeCombatStart()
    {
        AmmoMagazineRegistry.StartCombat(Owner);
        return Task.CompletedTask;
    }

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom room)
    {
        if (player != Owner)
            return false;

        int sets = rewards.Count(reward => reward is CardReward);
        if (sets == 0)
            return false;

        var options = CardCreationOptions.ForNonCombatWithDefaultOdds(
            new List<CardPoolModel> { ModelDb.CardPool<ReserveAmmoCardPool>() });

        bool addedReward = false;
        for (int i = 0; i < sets; i++)
        {
            CardRewardSets++;
            if (CardRewardSets % 3 == 0)
            {
                rewards.Add(new CardReward(options, 3, player));
                addedReward = true;
            }
        }

        return addedReward;
    }
}
