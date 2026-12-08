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

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class CoverPenetration() : KuguDaoKeCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null)
            return;

        var fired = AmmoMagazineRegistry.Get(Owner).Fire(1);
        decimal damage = DynamicVars.Damage.BaseValue;
        foreach (var ammo in fired)
            damage += AmmoEffects.FiringDamage(ammo);

        if (await CriticalHitResolver.TryTrigger(choiceContext, cardPlay.Target))
            await CreatureCmd.LoseBlock(choiceContext, cardPlay.Target, cardPlay.Target.Block, Owner.Creature);

        await DamageCmd.Attack(damage).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).Execute(choiceContext);

        foreach (var ammo in fired)
            await AmmoEffects.AfterFiring(choiceContext, this, cardPlay, ammo, damage);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(5m);
}
