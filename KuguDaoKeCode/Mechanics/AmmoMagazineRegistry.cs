using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Entities.Players;
using KuguDaoKe.KuguDaoKeCode.Relics;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

public static class AmmoMagazineRegistry
{
    private static readonly ConditionalWeakTable<Player, AmmoMagazine> Magazines = new();

    private static AmmoMagazine Create(Player player)
    {
        var magazine = new AmmoMagazine();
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
