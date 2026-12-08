namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

public static class AmmoEffects
{
    public static int FiringDamage(AmmoType ammo) => ammo switch
    {
        AmmoType.Metal => 3,
        AmmoType.Fire => 4,
        AmmoType.Ice => 2,
        AmmoType.Piercing => 3,
        AmmoType.Shotgun => 5,
        AmmoType.Magic => 4,
        _ => 0
    };
}
