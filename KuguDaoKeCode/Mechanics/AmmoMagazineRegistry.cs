using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Entities.Players;
using KuguDaoKe.KuguDaoKeCode.Relics;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

public static class AmmoMagazineRegistry
{
    private static readonly ConditionalWeakTable<Player, AmmoMagazine> Magazines = new();

    private static AmmoMagazine Create(Player player)
    {
        bool isMagicShooter = player.GetRelic<CowboyRevolver>() is CowboyRevolverAncient;
        var magazine = new AmmoMagazine(
            isMagicShooter ? 7 : AmmoMagazine.DefaultCapacity,
            metalBecomesMagic: isMagicShooter);
        magazine.Changed += () => player.GetRelic<CowboyRevolver>()?.UpdateMagazineDisplay(magazine);
        return magazine;
    }

    public static AmmoMagazine Get(Player player) => Magazines.GetValue(player, Create);

    public static void StartCombat(Player player)
    {
        Magazines.Remove(player);
        var magazine = Magazines.GetValue(player, Create);
        magazine.Load(AmmoType.Metal);
    }
}
