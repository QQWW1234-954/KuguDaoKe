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
public sealed class Bombardment() : KuguDaoKeCard(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(24m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null)
            return;

        var fired = AmmoMagazineRegistry.Get(Owner).Fire(2);
        decimal damage = DynamicVars.Damage.BaseValue;
        foreach (var ammo in fired)
            damage += AmmoEffects.FiringDamage(ammo);

        await DamageCmd.Attack(damage).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).Execute(choiceContext);

        var fired = AmmoMagazineRegistry.Get(Owner).Fire(2);
        decimal damage = DynamicVars.Damage.BaseValue;
        foreach (var ammo in fired)
            damage += AmmoEffects.FiringDamage(ammo);

        bool critical = await CriticalHitResolver.TryTrigger(choiceContext, cardPlay.Target);
        if (!critical)
        {
            var agility = Owner.Creature.GetPower<AgilityPower>();
            if (agility is not null && agility.Amount > 0)
                await PowerCmd.ModifyAmount(choiceContext, agility, -System.Math.Min(6, agility.Amount), Owner.Creature, this, false);

            var vigor = Owner.Creature.GetPower<VigorPower>();
            if (vigor is not null && vigor.Amount > 0)
                await PowerCmd.ModifyAmount(choiceContext, vigor, -System.Math.Min(6, vigor.Amount), Owner.Creature, this, false);
        }

        foreach (var ammo in fired)
            await AmmoEffects.AfterFiring(choiceContext, this, cardPlay, ammo, damage);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}
