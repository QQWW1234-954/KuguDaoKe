using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Mechanics;
using KuguDaoKe.KuguDaoKeCode.Powers;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class FlowingBulletDance() : KuguDaoKeCard(2, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(2m, ValueProp.Move),
        new DynamicVar("Agility", 2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var targets = CombatState!.HittableEnemies.ToList();
        var magazine = AmmoMagazineRegistry.Get(Owner);
        var fired = magazine.Fire(1);
        decimal damage = DynamicVars.Damage.BaseValue;
        if (fired.Count > 0)
            damage += AmmoEffects.FiringDamage(fired[0], magazine.LastFiredBulletNumbers[0]);

        var attack = DamageCmd.Attack(damage).WithHitCount(2)
            .FromCard(this, cardPlay).TargetingAllOpponents(CombatState);
        await attack.Execute(choiceContext);

        if (fired.Count > 0)
            await AmmoEffects.AfterFiringAll(choiceContext, this, cardPlay, fired[0], damage * 2m, targets);

        int successfulHits = attack.Results.SelectMany(hitResults => hitResults).Count(result => result.TotalDamage > 0);
        if (successfulHits > 0)
            await PowerCmd.Apply<AgilityPower>(choiceContext, Owner.Creature,
                DynamicVars["Agility"].BaseValue * successfulHits, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1m);
        DynamicVars["Agility"].UpgradeValueBy(1m);
    }
}
