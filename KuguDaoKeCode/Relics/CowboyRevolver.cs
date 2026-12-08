using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using KuguDaoKe.KuguDaoKeCode.Character;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Relics;

[Pool(typeof(Character.KuguDaoKeRelicPool))]
public sealed class CowboyRevolver : CustomRelicModel
{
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

    public override RelicRarity Rarity => RelicRarity.Starter;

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
