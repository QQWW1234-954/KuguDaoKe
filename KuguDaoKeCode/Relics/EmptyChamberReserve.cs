using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using KuguDaoKe.KuguDaoKeCode.Character;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Relics;

[Pool(typeof(KuguDaoKeRelicPool))]
public sealed class EmptyChamberReserve : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override Task AfterPlayerTurnStart(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner)
        {
            var magazine = AmmoMagazineRegistry.Get(player);
            if (magazine.IsEmpty)
                magazine.Load(AmmoType.Metal);
        }

        return Task.CompletedTask;
    }
}
