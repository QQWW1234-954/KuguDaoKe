using System.Collections.Generic;
using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using KuguDaoKe.KuguDaoKeCode.Relics;

namespace KuguDaoKe.KuguDaoKeCode.Character;

public class KuguDaoKeRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => KuguDaoKe.CharacterColor;
    public override bool SeenByDefault => true;

    protected override IEnumerable<RelicModel> GenerateAllRelics() =>
    [
        ModelDb.Relic<CowboyRevolver>(),
        ModelDb.Relic<CowboyRevolverAncient>(),
        ModelDb.Relic<BrassCatcher>(),
        ModelDb.Relic<EmptyChamberReserve>()
    ];
}
