using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using KuguDaoKe.KuguDaoKeCode.Cards;

namespace KuguDaoKe.KuguDaoKeCode.Powers;

public sealed class BulletStrengthPower : TemporaryStrengthPower, ICustomModel
{
    public override AbstractModel OriginModel => ModelDb.Card<PreloadFire>();
}
