using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using KuguDaoKe.KuguDaoKeCode.Powers;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class Scorn() : KuguDaoKeCard(1, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        decimal amount = Owner.CombatState.MaxEnergy;
        foreach (var enemy in CombatState!.HittableEnemies)
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, enemy, amount, Owner.Creature, this);
            await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, amount, Owner.Creature, this);
        }

        decimal loss = IsUpgraded ? 2m : 4m;
        var agility = Owner.Creature.GetPower<AgilityPower>();
        if (agility is not null && agility.Amount > 0)
            await PowerCmd.ModifyAmount(choiceContext, agility, -System.Math.Min(loss, agility.Amount), Owner.Creature, this, false);

        var vigor = Owner.Creature.GetPower<VigorPower>();
        if (vigor is not null && vigor.Amount > 0)
            await PowerCmd.ModifyAmount(choiceContext, vigor, -System.Math.Min(loss, vigor.Amount), Owner.Creature, this, false);
    }

    protected override void OnUpgrade()
    {
    }
}
