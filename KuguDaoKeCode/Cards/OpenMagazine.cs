using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class OpenMagazine() : KuguDaoKeCard(0, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Multiplier", 2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var targets = CombatState!.HittableEnemies.ToList();
        int bullets = AmmoMagazineRegistry.Get(Owner).Count;
        decimal damage = bullets * DynamicVars["Multiplier"].BaseValue;
        await DamageCmd.Attack(damage).FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState).Execute(choiceContext);

        bool triggered = false;
        foreach (var enemy in targets)
        {
            if (await CriticalHitResolver.TryTrigger(choiceContext, enemy))
                triggered = true;
        }

        if (triggered)
            await PowerCmd.Apply<DrawCardsNextTurnPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Multiplier"].UpgradeValueBy(1m);
}
