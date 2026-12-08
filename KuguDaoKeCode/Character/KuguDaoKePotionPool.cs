using System.Collections.Generic;
using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using KuguDaoKe.KuguDaoKeCode.Potions;

namespace KuguDaoKe.KuguDaoKeCode.Character;

public class KuguDaoKePotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => KuguDaoKe.CharacterColor;
    public override bool SeenByDefault => true;

    protected override IEnumerable<PotionModel> GenerateAllPotions() =>
    [
        ModelDb.Potion<MetalAmmoPotion>(),
        ModelDb.Potion<FireAmmoPotion>(),
        ModelDb.Potion<IceAmmoPotion>()
    ];
}
