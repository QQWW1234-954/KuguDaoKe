using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

public abstract class ReserveAmmoCard(AmmoType ammo, CardRarity rarity = CardRarity.Common)
    : KuguDaoKeCard(1, CardType.Skill, rarity, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => base.CanonicalKeywords.Append(CardKeyword.Exhaust);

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

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

[Pool(typeof(Character.ReserveAmmoCardPool))]
public sealed class PreloadMetal() : ReserveAmmoCard(AmmoType.Metal);
[Pool(typeof(Character.ReserveAmmoCardPool))]
public sealed class PreloadFire() : ReserveAmmoCard(AmmoType.Fire);
[Pool(typeof(Character.ReserveAmmoCardPool))]
public sealed class PreloadIce() : ReserveAmmoCard(AmmoType.Ice);
[Pool(typeof(Character.ReserveAmmoCardPool))]
public sealed class PreloadPiercing() : ReserveAmmoCard(AmmoType.Piercing, CardRarity.Rare);
