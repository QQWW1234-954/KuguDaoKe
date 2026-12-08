using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

public abstract class KuguDaoKeCard : CustomCardModel
{
    protected KuguDaoKeCard(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
        // 关键词在模型创建阶段加入原版集合，确保 HoverTips 在卡牌首次显示前已经可用。
        CardDescriptionHighlightPatch.AddKeywordsForCard(this);
    }
}
