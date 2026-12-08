using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Combat;
using KuguCharacter = KuguDaoKe.KuguDaoKeCode.Character.KuguDaoKe;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

[HarmonyPatch(typeof(NCombatUi), nameof(NCombatUi.Activate))]
internal static class AmmoMagazineHudActivatePatch
{
    [HarmonyPostfix]
    private static void Postfix(NCombatUi __instance, CombatState state)
    {
        AmmoMagazineHud.RemoveFrom(__instance.EnergyCounterContainer);

        Player? player = LocalContext.GetMe(state);
        if (player == null || player.Character is not KuguCharacter)
            return;

        var hud = new AmmoMagazineHud(AmmoMagazineRegistry.Get(player));
        __instance.EnergyCounterContainer.AddChild(hud);
    }
}

[HarmonyPatch(typeof(NCombatUi), nameof(NCombatUi.Deactivate))]
internal static class AmmoMagazineHudDeactivatePatch
{
    [HarmonyPostfix]
    private static void Postfix(NCombatUi __instance)
    {
        AmmoMagazineHud.RemoveFrom(__instance.EnergyCounterContainer);
    }
}
