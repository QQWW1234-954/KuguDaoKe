using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Mechanics;
using KuguDaoKe.KuguDaoKeCode.Powers;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class Bombardment() : KuguDaoKeCard(3, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(24m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null)
            return;

        bool critical = await CriticalHitResolver.TryTrigger(choiceContext, cardPlay.Target);
        if (!critical)
        {
            var agility = Owner.Creature.GetPower<AgilityPower>();
            for (int i = 0; i < 6 && agility is not null && agility.Amount > 0; i++)
                await PowerCmd.Decrement(agility);

            var vigor = Owner.Creature.GetPower<VigorPower>();
            for (int i = 0; i < 6 && vigor is not null && vigor.Amount > 0; i++)
                await PowerCmd.Decrement(vigor);
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}
