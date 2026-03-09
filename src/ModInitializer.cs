using HarmonyLib;
using InfiniteSpire.relics;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace InfiniteSpire;

[ModInitializer("Initialize")]
public static class ModInitializer
{
    public static void Initialize()
    {
        var harmony = new Harmony("InfiniteSpire2.InfiniteSpire2");
        harmony.PatchAll();
        
        ModHelper.AddModelToPool<EventRelicPool, GraveLocket>();
        ModHelper.AddModelToPool<EventRelicPool, UmbralEffigy>();
        ModHelper.AddModelToPool<EventRelicPool, Veilshard>();
    }
}
