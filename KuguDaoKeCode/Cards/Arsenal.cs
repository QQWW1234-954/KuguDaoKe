using System.Collections.Generic;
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
public sealed class Arsenal() : KuguDaoKeCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Strength", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature,
            DynamicVars["Strength"].BaseValue, Owner.Creature, this);

        var magazine = AmmoMagazineRegistry.Get(Owner);
        foreach (var ammo in new[] { AmmoType.Fire, AmmoType.Ice, AmmoType.Piercing })
        {
            for (int i = 0; i < 2; i++)
            {
                var ejected = magazine.Load(ammo);
                if (ejected is { } oldAmmo)
                    await AmmoEffects.ApplyEjection(choiceContext, this, cardPlay, oldAmmo);
            }
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}
