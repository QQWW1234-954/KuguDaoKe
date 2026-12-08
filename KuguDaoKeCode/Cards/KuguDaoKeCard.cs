using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

public abstract class KuguDaoKeCard(int cost, CardType type, CardRarity rarity, TargetType target, bool autoAdd = true)
    : CustomCardModel(cost, type, rarity, target, showInCardLibrary: true, autoAdd: autoAdd)
{
    // The mod currently ships without individual card portraits. Use the game's
    // built-in missing-art portrait instead of requesting nonexistent pool assets.
    public override string PortraitPath => CardModel.MissingPortraitPath;
    public override string BetaPortraitPath => CardModel.MissingPortraitPath;
}
