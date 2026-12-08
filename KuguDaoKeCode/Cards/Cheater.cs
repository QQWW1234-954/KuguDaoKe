using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.HoverTips;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class Cheater() : KuguDaoKeCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    // 这里只添加悬浮说明，不把“保留”写入本卡 Keywords，避免错误地让老千自身获得保留效果。
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Retain)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var drawPile = PileType.Draw.GetPile(Owner);
        if (drawPile.Cards.Count == 0)
            return;

        var prompt = new LocString("cards", "KUGUDAOKE-CHEATER.selectionScreenPrompt");
        var prefs = new CardSelectorPrefs(prompt, 1);
        var selected = (await CardSelectCmd.FromCombatPile(
            choiceContext, drawPile, Owner, prefs)).FirstOrDefault();

        if (selected is null)
            return;

        if (selected.Keywords.Contains(CardKeyword.Retain))
        {
            int currentCost = selected.EnergyCost.GetWithModifiers(CostModifiers.All);
            selected.EnergyCost.SetUntilPlayed(System.Math.Max(0, currentCost - 1), reduceOnly: true);
        }
        else
        {
            selected.AddKeyword(CardKeyword.Retain);
        }

        await CardPileCmd.Add(selected, PileType.Hand, CardPilePosition.Bottom, this);
    }

    protected override void OnUpgrade()
    {
    }
}
