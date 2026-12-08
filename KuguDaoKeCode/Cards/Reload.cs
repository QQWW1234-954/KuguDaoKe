using System.Collections.Generic;
using BaseLib.Utils;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class Reload : KuguDaoKeCard
{
    public Reload() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self, autoAdd: false) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Ammo", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var magazine = AmmoMagazineRegistry.Get(Owner);
        int amount = (int)DynamicVars["Ammo"].BaseValue;
        for (int i = 0; i < amount; i++)
        {
            var ejected = magazine.Load(AmmoType.Metal);
            if (ejected is { } oldAmmo)
                await AmmoEffects.ApplyEjection(choiceContext, this, cardPlay, oldAmmo);
        }

        await CardPileCmd.Add(this, PileType.Hand, CardPilePosition.Bottom, this);
    }

    protected override void OnUpgrade() => DynamicVars["Ammo"].UpgradeValueBy(1m);
}
