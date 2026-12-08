using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

public abstract class KuguDaoKeCard(int cost, CardType type, CardRarity rarity, TargetType target)
    : CustomCardModel(cost, type, rarity, target)
{
}
