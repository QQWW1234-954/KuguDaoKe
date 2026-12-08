using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Cards;

namespace KuguDaoKe.KuguDaoKeCode.Powers;

public sealed class DrunkPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    private int DrunkCardsInHand()
    {
        if (Owner.Player is not { } player)
            return 0;

        return PileType.Hand.GetPile(player).Cards.Count(card => card is Drunk or Tipsy);
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (dealer != Owner || cardSource?.Owner.Creature != Owner)
            return 0m;

        return DrunkCardsInHand();
    }

    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (side != CombatSide.Player || Owner.Player is null)
            return;

        int count = DrunkCardsInHand();
        if (count > 0)
            await PowerCmd.Apply<VulnerablePower>(choiceContext, Owner, count, Owner, null);
    }
}
