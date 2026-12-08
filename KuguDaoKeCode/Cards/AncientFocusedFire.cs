using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

/// <summary>
/// 火力集中的先古形态，由古老之牙转化获得。
/// </summary>
[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class AncientFocusedFire() : KuguDaoKeCard(1, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move),
        new PowerVar<VulnerablePower>(2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var magazine = AmmoMagazineRegistry.Get(Owner);
        var fired = magazine.Fire(2);
        decimal damage = DynamicVars.Damage.BaseValue;
        for (int i = 0; i < fired.Count; i++)
            damage += AmmoEffects.FiringDamage(fired[i], magazine.LastFiredBulletNumbers[i]);

        await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target,
            DynamicVars["Vulnerable"].BaseValue, Owner.Creature, this);
        foreach (var ammo in fired)
            await AmmoEffects.AfterFiring(choiceContext, this, cardPlay, ammo, damage);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["Vulnerable"].UpgradeValueBy(1m);
    }
}
