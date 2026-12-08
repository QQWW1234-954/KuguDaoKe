using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class HaveBackup() : KuguDaoKeCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        IsUpgraded ? [] : [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var magazine = AmmoMagazineRegistry.Get(Owner);
        var ejected = magazine.Eject(magazine.Count);

        foreach (var ammo in ejected)
            await AmmoEffects.ApplyEjection(choiceContext, this, cardPlay, ammo);

        if (ejected.Count > 0)
            magazine.Load(ejected[0]);
    }

    protected override void OnUpgrade()
    {
    }
}
