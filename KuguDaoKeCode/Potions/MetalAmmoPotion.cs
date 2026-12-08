using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using KuguDaoKe.KuguDaoKeCode.Character;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Potions;

[Pool(typeof(KuguDaoKePotionPool))]
public sealed class MetalAmmoPotion : CustomPotionModel
{
    public MetalAmmoPotion() : base(false) { }
    public override string? CustomPackedImagePath => ImageHelper.GetImagePath("powers/missing_power.png");
    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        var magazine = AmmoMagazineRegistry.Get(Owner);
        int amount = System.Math.Min(2, magazine.Capacity - magazine.Count);
        for (int i = 0; i < amount; i++)
            magazine.Load(AmmoType.Metal);

        return Task.CompletedTask;
    }
}
