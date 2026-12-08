using System.Collections.Generic;
using System.Linq;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

public abstract class KuguDaoKeCard : CustomCardModel
{
    protected KuguDaoKeCard(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        base.CanonicalKeywords.Concat(CardDescriptionHighlightPatch.GetCanonicalKeywords(this));

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        CardDescriptionHighlightPatch.GetExtraHoverTips(this);
}
