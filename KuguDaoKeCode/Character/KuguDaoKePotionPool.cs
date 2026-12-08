using BaseLib.Abstracts;
using Godot;

namespace KuguDaoKe.KuguDaoKeCode.Character;

public class KuguDaoKePotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => KuguDaoKe.CharacterColor;
    public override bool SeenByDefault => true;
}
