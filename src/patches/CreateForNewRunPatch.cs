using HarmonyLib;
using MegaCrit.Sts2.Core.Runs;

namespace InfiniteSpire.patches;

[HarmonyPatch(typeof(RunState), nameof(RunState.CreateForNewRun))]
public class CreateForNewRunPatch
{
    [HarmonyPostfix]
    public static void Postfix(string seed)
    {
        InfiniteSpire.InitRng(seed);
    }
}
