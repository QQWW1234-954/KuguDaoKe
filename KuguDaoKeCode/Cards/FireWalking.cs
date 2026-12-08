using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using KuguDaoKe.KuguDaoKeCode.Powers;
using MegaCrit.Sts2.Core.Models.Powers;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class FireWalking() : KuguDaoKeCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Vitality", 5m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        decimal agility = 0m;
        var agilityPower = Owner.Creature.GetPower<AgilityPower>();
        if (agilityPower is not null)
        {
            agility = agilityPower.Amount;
            await PowerCmd.Remove(agilityPower);
        }

        await PowerCmd.Apply<VigorPower>(choiceContext, Owner.Creature,
            DynamicVars["Vitality"].BaseValue + agility, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Vitality"].UpgradeValueBy(3m);
}
