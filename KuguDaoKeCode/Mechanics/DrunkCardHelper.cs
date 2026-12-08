using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using KuguDaoKe.KuguDaoKeCode.Cards;

namespace KuguDaoKe.KuguDaoKeCode.Mechanics;

public static class DrunkCardHelper
{
    public static int CountInHand(Player player) =>
        PileType.Hand.GetPile(player).Cards.Count(card => card is Drunk or Tipsy);

    public static async Task AddToPile(PlayerChoiceContext context, CardModel source, PileType pile)
    {
        var card = source.CombatState!.CreateCard<Drunk>(source.Owner);
        await CardPileCmd.AddGeneratedCardToCombat(card, pile, source.Owner, true);
    }
}
