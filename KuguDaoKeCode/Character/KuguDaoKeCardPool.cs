using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using KuguDaoKe.KuguDaoKeCode.Cards;

namespace KuguDaoKe.KuguDaoKeCode.Character;

public class KuguDaoKeCardPool : CustomCardPoolModel
{
    public override string Title => KuguDaoKe.CharacterId;
    public override float H => 0.98f;
    public override float S => 0.78f;
    public override float V => 0.72f;
    public override Color DeckEntryCardColor => new("8b2635");
    public override bool IsColorless => false;
    public override bool SeenByDefault => true;

    // These two starter cards are deliberately listed here rather than relying
    // on late auto-registration, so CardModel.Pool always resolves for them.
    protected override CardModel[] GenerateAllCards() =>
    [
        ModelDb.Card<FocusedFire>(),
        ModelDb.Card<Reload>()
    ];
}
