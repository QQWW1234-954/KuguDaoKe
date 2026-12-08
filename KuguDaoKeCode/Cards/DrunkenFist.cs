using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class DrunkenFist() : KuguDaoKeCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move),
        new DamageVar("DrunkBonus", 2m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null)
            return;

        int drunkCount =
            PileType.Draw.GetPile(Owner).Cards.Count(card => card is Drunk or Tipsy)
            + PileType.Hand.GetPile(Owner).Cards.Count(card => card is Drunk or Tipsy)
            + PileType.Discard.GetPile(Owner).Cards.Count(card => card is Drunk or Tipsy)
            + PileType.Exhaust.GetPile(Owner).Cards.Count(card => card is Drunk or Tipsy);

        decimal damage = DynamicVars.Damage.BaseValue
            + drunkCount * DynamicVars["DrunkBonus"].BaseValue;

        await DamageCmd.Attack(damage).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["DrunkBonus"].UpgradeValueBy(1m);
    }
}
