using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace KuguDaoKe.KuguDaoKeCode.Powers;

public sealed class VitalityPower : CustomPowerModel
{
    protected override object InitInternalData() => new Data();

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => true;

    public override Task BeforeAttack(AttackCommand command)
    {
        if (command.Attacker != Owner || !command.DamageProps.IsPoweredAttack())
            return Task.CompletedTask;

        var data = GetInternalData<Data>();
        if (data.CommandToModify is not null)
            return Task.CompletedTask;

        if (command.ModelSource is not null && command.ModelSource is not CardModel)
            return Task.CompletedTask;

        data.CommandToModify = command;
        data.AmountAtAttackStart = Amount;
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageAdditive(Creature target, decimal amount, ValueProp props, Creature dealer, CardModel? cardSource)
    {
        if (Owner != dealer || !props.IsPoweredAttack())
            return 0m;

        var data = GetInternalData<Data>();
        if (data.CommandToModify is not null && cardSource is not null && cardSource != data.CommandToModify.ModelSource)
            return 0m;

        if (data.CommandToModify is not null && data.CommandToModify.Attacker != dealer)
            return 0m;

        return Amount;
    }

    public override async Task AfterAttack(AttackCommand command)
    {
        var data = GetInternalData<Data>();
        if (command != data.CommandToModify)
            return;

        data.CommandToModify = null;
        await PowerCmd.ModifyAmount(this, -data.AmountAtAttackStart, null, null, false);
        data.AmountAtAttackStart = 0;
    }

    private sealed class Data
    {
        public AttackCommand? CommandToModify;
        public int AmountAtAttackStart;
    }
}
