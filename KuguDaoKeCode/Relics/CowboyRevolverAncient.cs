using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;

namespace KuguDaoKe.KuguDaoKeCode.Relics;

/// <summary>
/// 魔弹射手：牛仔左轮经先古强化后的版本。
/// 七发弹仓；开战装填一颗魔弹；金属弹装填时转化为魔弹；第七颗击发子弹的弹药伤害翻倍。
/// </summary>
[Pool(typeof(Character.KuguDaoKeRelicPool))]
public sealed class CowboyRevolverAncient : CowboyRevolver
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override RelicModel? GetUpgradeReplacement() => null;
}
