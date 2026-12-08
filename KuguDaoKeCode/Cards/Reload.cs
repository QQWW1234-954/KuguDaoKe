using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

public sealed class Reload() : KuguDaoKeCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Ammo", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var magazine = AmmoMagazineRegistry.Get(Owner);
        int amount = DynamicVars["Ammo"].BaseValue.IntValue;
        for (int i = 0; i < amount; i++)
        {
            var ejected = magazine.Load(AmmoType.Metal);
            if (ejected == AmmoType.Metal)
                await CreatureCmd.GainBlock(Owner.Creature, 3m, ValueProp.Unpowered, cardPlay);
        }

        await CardPileCmd.Add(this, PileType.Hand, CardPilePosition.Bottom, this);
    }

    protected override void OnUpgrade() => DynamicVars["Ammo"].UpgradeValueBy(1m);
}
