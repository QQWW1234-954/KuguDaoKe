using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class BorrowWine() : KuguDaoKeCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var drunkCards = PileType.Hand.GetPile(Owner).Cards
            .Where(card => card is Drunk or Tipsy)
            .ToList();

        foreach (var drunk in drunkCards)
        {
            await CardPileCmd.Add(drunk, PileType.Exhaust, CardPilePosition.Bottom, this);

            CardModel[] reserveCards =
            [
                ModelDb.Card<PreloadMetal>(),
                ModelDb.Card<PreloadFire>(),
                ModelDb.Card<PreloadIce>(),
                ModelDb.Card<PreloadPiercing>()
            ];

            var generated = Owner.RunState.Rng.CombatTargets.NextItem<CardModel>(reserveCards);
            if (IsUpgraded)
            {
                generated.UpgradeInternal();
                generated.FinalizeUpgradeInternal();
            }

            await CardPileCmd.Add(generated, PileType.Hand, CardPilePosition.Bottom, this);
        }
    }

    protected override void OnUpgrade()
    {
    }
}
