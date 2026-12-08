using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Mechanics;
using KuguDaoKe.KuguDaoKeCode.Powers;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class Pickpocket() : KuguDaoKeCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new DynamicVar("Buffs", 2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null)
            return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).Execute(choiceContext);

        var buffs = cardPlay.Target.Powers
            .Where(power => power.Type == PowerType.Buff)
            .Take(DynamicVars["Buffs"].IntValue)
            .ToList();

        foreach (var buff in buffs)
            await PowerCmd.Remove(buff);

        if (await CriticalHitResolver.TryTrigger(choiceContext, cardPlay.Target) && buffs.Count > 0)
        {
            await PowerCmd.Apply<AgilityPower>(choiceContext, Owner.Creature, buffs.Count, Owner.Creature, this);
            await PowerCmd.Apply<VigorPower>(choiceContext, Owner.Creature, buffs.Count, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["Buffs"].UpgradeValueBy(1m);
    }
}
