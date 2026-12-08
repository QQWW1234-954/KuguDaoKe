using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Entities.Players;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

public static class AmmoMagazineRegistry
{
    private static readonly ConditionalWeakTable<Player, AmmoMagazine> Magazines = new();

    public static AmmoMagazine Get(Player player) => Magazines.GetValue(player, _ => new AmmoMagazine());

    public static void StartCombat(Player player)
    {
        Magazines.Remove(player);
        var magazine = Magazines.GetValue(player, _ => new AmmoMagazine());
        magazine.Load(AmmoType.Metal);
    }
}
