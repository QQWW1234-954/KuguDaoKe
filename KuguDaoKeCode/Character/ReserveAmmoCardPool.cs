using BaseLib.Abstracts;
using Godot;

namespace KuguDaoKe.KuguDaoKeCode.Character;

public class ReserveAmmoCardPool : CustomCardPoolModel
{
    public override string Title => "KuguDaoKeReserveAmmo";
    public override float H => 0.98f;
    public override float S => 0.78f;
    public override float V => 0.72f;
    public override Color DeckEntryCardColor => new("8b2635");
    public override bool IsColorless => false;
    public override bool SeenByDefault => true;
}
