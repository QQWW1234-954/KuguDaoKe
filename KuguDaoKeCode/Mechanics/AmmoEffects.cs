using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Powers;
using KuguDaoKe.KuguDaoKeCode.Relics;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

public static class AmmoEffects
{
    public static int FiringDamage(AmmoType ammo, int bulletNumber = 0)
    {
        int damage = ammo switch
        {
            AmmoType.Metal => 3,
            AmmoType.Fire => 4,
            AmmoType.Ice => 2,
            AmmoType.Piercing => 3,
            AmmoType.Shotgun => 5,
            AmmoType.Magic => 4,
            _ => 0
        };

        return bulletNumber > 0 && bulletNumber % 7 == 0 ? damage * 2 : damage;
    }

    /// <summary>魔弹可在卡牌检查特定弹种时视为对应弹种。</summary>
    public static bool IsAmmo(AmmoType actual, AmmoType requested) =>
        actual == requested || actual == AmmoType.Magic;

    public static async Task AfterFiring(PlayerChoiceContext context, CardModel source, CardPlay play, AmmoType ammo, decimal attackDamage)
    {
        if (ammo == AmmoType.Fire)
            await PowerCmd.Apply<BulletStrengthPower>(context, source.Owner.Creature, 1m, source.Owner.Creature, source);

        if (play.Target is not { } target)
            return;

        if (ammo == AmmoType.Ice)
            await PowerCmd.Apply<WeakPower>(context, target, 1m, source.Owner.Creature, source);
        else if (ammo == AmmoType.Piercing)
            await CreatureCmd.LoseBlock(context, target, attackDamage, source.Owner.Creature);
    }

    public static async Task AfterFiringAll(PlayerChoiceContext context, CardModel source, CardPlay play, AmmoType ammo, decimal attackDamage, IEnumerable<Creature> targets)
    {
        if (ammo == AmmoType.Fire)
            await PowerCmd.Apply<BulletStrengthPower>(context, source.Owner.Creature, 1m, source.Owner.Creature, source);

        foreach (var target in targets.Where(target => target.IsAlive))
        {
            if (ammo == AmmoType.Ice)
                await PowerCmd.Apply<WeakPower>(context, target, 1m, source.Owner.Creature, source);
            else if (ammo == AmmoType.Piercing)
                await CreatureCmd.LoseBlock(context, target, attackDamage, source.Owner.Creature);
        }
    }

    public static async Task ApplyEjection(PlayerChoiceContext context, CardModel source, CardPlay play, AmmoType ammo)
    {
        switch (ammo)
        {
            case AmmoType.Metal:
                await CreatureCmd.GainBlock(source.Owner.Creature, 3m, ValueProp.Unpowered, play);
                break;
            case AmmoType.Fire:
                await DamageCmd.Attack(3m).FromCard(source, play)
                    .TargetingRandomOpponents(source.CombatState).Execute(context);
                await PowerCmd.Apply<BulletStrengthPower>(context, source.Owner.Creature, 1m, source.Owner.Creature, source);
                break;
            case AmmoType.Ice:
                await CreatureCmd.GainBlock(source.Owner.Creature, 4m, ValueProp.Unpowered, play);
                var enemies = source.CombatState.GetOpponentsOf(source.Owner.Creature).Where(c => c.IsAlive).ToList();
                if (enemies.Count > 0)
                {
                    var enemy = source.Owner.RunState.Rng.CombatTargets.NextItem<Creature>(enemies);
                    await PowerCmd.Apply<WeakPower>(context, enemy, 1m, source.Owner.Creature, source);
                }
                break;
            case AmmoType.Piercing:
                await CreatureCmd.GainBlock(source.Owner.Creature, 4m, ValueProp.Unpowered, play);
                break;
            case AmmoType.Shotgun:
                await DamageCmd.Attack(5m).FromCard(source, play)
                    .TargetingRandomOpponents(source.CombatState).Execute(context);
                break;
            case AmmoType.Magic:
                await CreatureCmd.GainBlock(source.Owner.Creature, 4m, ValueProp.Unpowered, play);
                await CardPileCmd.Draw(context, 1m, source.Owner);
                break;
        }

        if (source.Owner.GetRelic<BrassCatcher>() is not null)
            await CreatureCmd.GainBlock(source.Owner.Creature, 2m, ValueProp.Unpowered, play);
    }
}
