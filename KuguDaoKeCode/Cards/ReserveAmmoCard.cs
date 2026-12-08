using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

public abstract class ReserveAmmoCard(AmmoType ammo)
    : KuguDaoKeCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var magazine = AmmoMagazineRegistry.Get(Owner);
        for (int i = 0; i < 2; i++)
        {
            var ejected = magazine.Load(ammo);
            if (ejected is { } oldAmmo)
                await AmmoEffects.ApplyEjection(choiceContext, this, cardPlay, oldAmmo);
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1m);
}

public sealed class PreloadMetal() : ReserveAmmoCard(AmmoType.Metal);
public sealed class PreloadFire() : ReserveAmmoCard(AmmoType.Fire);
public sealed class PreloadIce() : ReserveAmmoCard(AmmoType.Ice);
public sealed class PreloadPiercing() : ReserveAmmoCard(AmmoType.Piercing);
