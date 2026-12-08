using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe.KuguDaoKeCode.Cards;

[Pool(typeof(Character.KuguDaoKeCardPool))]
public sealed class SlightChange() : KuguDaoKeCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Ammo", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var magazine = AmmoMagazineRegistry.Get(Owner);
        var rng = Owner.RunState.Rng.CombatTargets;
        var indexes = Enumerable.Range(0, magazine.Count).ToList();
        var commonAmmo = new[] { AmmoType.Metal, AmmoType.Fire, AmmoType.Ice, AmmoType.Piercing };

        int changes = System.Math.Min(DynamicVars["Ammo"].IntValue, indexes.Count);
        for (int i = 0; i < changes; i++)
        {
            int selectedIndex = rng.NextInt(indexes.Count);
            int slot = indexes[selectedIndex];
            indexes.RemoveAt(selectedIndex);

            var current = magazine.Slots[slot];
            var alternatives = commonAmmo.Where(ammo => ammo != current).ToArray();
            if (alternatives.Length == 0)
                continue;

            var replacement = rng.NextItem<AmmoType>(alternatives);
            magazine.ReplaceAt(slot, replacement);
        }

        bool vulnerableEnemyExists = Owner.Creature.CombatState.GetOpponentsOf(Owner.Creature)
            .Any(enemy => enemy.IsAlive && (enemy.GetPower<VulnerablePower>()?.Amount ?? 0) > 0);
        if (vulnerableEnemyExists)
            await CardPileCmd.Draw(choiceContext, 1m, Owner);
    }

    protected override void OnUpgrade() => DynamicVars["Ammo"].UpgradeValueBy(1m);
}
