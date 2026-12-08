using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Character;

namespace KuguDaoKe.KuguDaoKeCode.Relics;

[Pool(typeof(KuguDaoKeRelicPool))]
public sealed class BrassCatcher : CustomRelicModel
{
    public BrassCatcher() : base(false) { }
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    public override string PackedIconPath => ImageHelper.GetImagePath("powers/missing_power.png");
    protected override string PackedIconOutlinePath => ImageHelper.GetImagePath("powers/missing_power.png");
    protected override string BigIconPath => ImageHelper.GetImagePath("powers/missing_power.png");
}
