using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Relics;

[Pool(typeof(Character.KuguDaoKeRelicPool))]
public sealed class CowboyRevolver : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override Task BeforeCombatStart()
    {
        AmmoMagazineRegistry.StartCombat(Owner);
        return Task.CompletedTask;
    }
}
