using System.Reflection;
using BaseLib.Abstracts;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using KuguDaoKe.KuguDaoKeCode.Powers;
using KuguDaoKe.KuguDaoKeCode.Mechanics;

namespace KuguDaoKe;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "KuguDaoKe";
    public const string ResPath = $"res://{ModId}";
    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        KuguDaoKeKeywordRegistry.Register();

        var assembly = Assembly.GetExecutingAssembly();
        var harmony = new Harmony(ModId);
        harmony.PatchAll(assembly);
        ModelDb.Inject(typeof(BulletStrengthPower));
        ModelDb.Inject(typeof(AgilityPower));
    }
}
