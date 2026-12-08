using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class Barrage() : KuguDaoKeCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(0m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null)
            return;

        var magazine = AmmoMagazineRegistry.Get(Owner);
        var fired = magazine.Fire(2);
        for (int i = 0; i < 2; i++)
        {
            decimal damage = DynamicVars.Damage.BaseValue;
            if (i < fired.Count)
                damage += AmmoEffects.FiringDamage(fired[i], magazine.LastFiredBulletNumbers[i]);

            await DamageCmd.Attack(damage).FromCard(this, cardPlay)
                .Targeting(cardPlay.Target).Execute(choiceContext);

            if (i < fired.Count)
                await AmmoEffects.AfterFiring(choiceContext, this, cardPlay, fired[i], damage);
        }

        if (fired.Count < 2)
            await PlayerCmd.GainEnergy(1m, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m);
}
