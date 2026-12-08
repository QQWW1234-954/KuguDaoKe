using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Mechanics;
using KuguDaoKe.KuguDaoKeCode.Relics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class ReadyAndWaiting() : KuguDaoKeCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy), IFireCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(14m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null)
            return;

        var magazine = AmmoMagazineRegistry.Get(Owner);
        var fired = magazine.Fire(1);
        decimal damage = DynamicVars.Damage.BaseValue;
        if (fired.Count > 0)
            damage += AmmoEffects.FiringDamage(fired[0]);

        await DamageCmd.Attack(damage).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).Execute(choiceContext);

        if (fired.Count > 0)
            await AmmoEffects.AfterFiring(choiceContext, this, cardPlay, fired[0], damage);

        if (await CriticalHitResolver.TryTrigger(choiceContext, cardPlay.Target))
        {
            var ejected = magazine.Load(AmmoType.Metal);
            if (ejected is { } oldAmmo)
                await AmmoEffects.ApplyEjection(choiceContext, this, cardPlay, oldAmmo);
        }

        Owner.GetRelic<CowboyRevolver>()?.GrantFreeNextFireCard();
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}
