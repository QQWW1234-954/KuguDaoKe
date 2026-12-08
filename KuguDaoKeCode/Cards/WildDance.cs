using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using KuguDaoKe.KuguDaoKeCode.Mechanics;
using KuguDaoKe.KuguDaoKeCode.Powers;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class WildDance() : KuguDaoKeCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Agility", 6m),
        new DynamicVar("Cards", 1m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var magazine = AmmoMagazineRegistry.Get(Owner);
        var ejected = magazine.Eject(magazine.Count);
        int distinctAmmo = ejected.Distinct().Count();

        foreach (var ammo in ejected)
        {
            await AmmoEffects.ApplyEjection(choiceContext, this, cardPlay, ammo);
            await PowerCmd.Apply<AgilityPower>(choiceContext, Owner.Creature,
                DynamicVars["Agility"].BaseValue, Owner.Creature, this);
        }

        if (distinctAmmo >= 2)
            await CardPileCmd.Draw(choiceContext, DynamicVars["Cards"].BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Agility"].UpgradeValueBy(2m);
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
