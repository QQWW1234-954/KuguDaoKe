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
public sealed class OpenMagazine() : KuguDaoKeCard(0, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Multiplier", 2m),
        new DynamicVar("CriticalMultiplier", 3m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int bullets = AmmoMagazineRegistry.Get(Owner).Count;
        decimal damage = bullets * DynamicVars["Multiplier"].BaseValue;
        await DamageCmd.Attack(damage).FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!).Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars["Multiplier"].UpgradeValueBy(1m);
}
