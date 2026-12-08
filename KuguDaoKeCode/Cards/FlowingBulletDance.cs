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
        var fired = AmmoMagazineRegistry.Get(Owner).Fire(1);
        if (fired.Count > 0)
        {
            // The bullet is consumed here; the card's two attack volleys resolve independently.
            await AmmoEffects.AfterFiring(choiceContext, this, cardPlay, fired[0], DynamicVars.Damage.BaseValue);
        }

        int hitCount = CombatState!.HittableEnemies.Count() * 2;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(2)
            .FromCard(this, cardPlay).TargetingAllOpponents(CombatState).Execute(choiceContext);

        if (hitCount > 0)
            await PowerCmd.Apply<AgilityPower>(choiceContext, Owner.Creature,
                DynamicVars["Agility"].BaseValue * hitCount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1m);
        DynamicVars["Agility"].UpgradeValueBy(1m);
    }
}
