using System;
using BaseLib.Abstracts;
using BaseLib.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class FocusedFire : KuguDaoKeCard, ITranscendenceCard
{
    public FocusedFire() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy, autoAdd: false) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new PowerVar<VulnerablePower>(1m)
    ];

    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<AncientFocusedFire>();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var magazine = AmmoMagazineRegistry.Get(Owner);
        var fired = magazine.Fire(1);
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
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["Vulnerable"].UpgradeValueBy(1m);
    }
}
