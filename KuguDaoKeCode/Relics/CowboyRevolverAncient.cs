using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using KuguDaoKe.KuguDaoKeCode.Character;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Relics;

/// <summary>
/// 牛仔左轮经触碰奥罗巴斯强化后的先古版本。
/// </summary>
[Pool(typeof(Character.KuguDaoKeRelicPool))]
public sealed class CowboyRevolverAncient : CowboyRevolver
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override RelicModel? GetUpgradeReplacement() => null;

    public override Task BeforeCombatStart()
    {
        AmmoMagazineRegistry.StartCombat(Owner);
        AmmoMagazineRegistry.Get(Owner).Load(AmmoType.Metal);
        return Task.CompletedTask;
    }
}
