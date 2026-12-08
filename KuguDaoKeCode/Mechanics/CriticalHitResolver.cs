using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

public static class CriticalHitResolver
{
    public static async Task<bool> TryTrigger(PlayerChoiceContext choiceContext, Creature target)
    {
        var vulnerable = target.GetPower<VulnerablePower>();
        if (vulnerable is null || vulnerable.Amount <= 0)
            return false;

        await PowerCmd.Decrement(vulnerable);
        return true;
    }
}
