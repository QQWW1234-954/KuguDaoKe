using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Character;

namespace KuguDaoKe.KuguDaoKeCode.Relics;

[Pool(typeof(KuguDaoKeRelicPool))]
public sealed class BrassCatcher : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
}
