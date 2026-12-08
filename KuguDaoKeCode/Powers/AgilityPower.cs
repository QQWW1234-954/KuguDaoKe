using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace KuguDaoKe.KuguDaoKeCode.Powers;

public sealed class AgilityPower : CustomPowerModel
{
    private CardModel? _cardToConsume;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => true;

    public override decimal ModifyBlockAdditive(Creature target, decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (target != Owner || cardSource is null || cardSource.Owner.Creature != Owner)
            return 0m;

        if (!props.IsPoweredCardOrMonsterMoveBlock())
            return 0m;

        return Amount;
    }

    public override Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (amount > 0m && creature == Owner && cardSource is not null && cardSource.Owner.Creature == Owner)
        {
            AssertMutable();
            _cardToConsume = cardSource;
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (_cardToConsume == cardPlay.Card)
        {
            AssertMutable();
            _cardToConsume = null;
            await PowerCmd.Remove(this);
        }
    }
}
