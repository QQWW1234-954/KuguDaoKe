using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Powers;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class Spark() : KuguDaoKeCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("BlockPerAgility", 2m),
        new DamageVar("DamagePerVigor", 2m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null)
            return;

        int agility = 0;
        var agilityPower = Owner.Creature.GetPower<AgilityPower>();
        if (agilityPower is not null)
        {
            agility = System.Math.Max(0, agilityPower.Amount);
            await PowerCmd.Remove(agilityPower);
        }

        int vigor = 0;
        var vigorPower = Owner.Creature.GetPower<VigorPower>();
        if (vigorPower is not null)
        {
            vigor = System.Math.Max(0, vigorPower.Amount);
            await PowerCmd.Remove(vigorPower);
        }

        if (agility > 0)
            await CreatureCmd.GainBlock(Owner.Creature,
                agility * DynamicVars["BlockPerAgility"].BaseValue, ValueProp.Move, cardPlay);

        decimal damage = vigor * DynamicVars["DamagePerVigor"].BaseValue;
        if (damage > 0)
            await DamageCmd.Attack(damage).FromCard(this, cardPlay)
                .Targeting(cardPlay.Target).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["BlockPerAgility"].UpgradeValueBy(1m);
        DynamicVars["DamagePerVigor"].UpgradeValueBy(1m);
    }
}
