using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Runs;

namespace EndlessModeRedux.patches;

[HarmonyPatch(typeof(RunManager), nameof(RunManager.EnterNextAct))]
public class EnterNextActPatch
{
    [HarmonyPrefix]
    public static bool Postfix(RunManager __instance)
    {
        EndlessModeRedux.InternalActCount++;
        Log.Info("Patch EnterNextAct Running...");
        RunState? state = Traverse.Create(__instance)
            .Property<RunState?>("State")
            .Value;
        
        Log.Info("Patch EnterNextAct After Grabbing the state");
        var allAncientSize = ModelDb.AllAncients.Count();

        if (EndlessModeRedux.EndlessEnabled && state != null && state.CurrentActIndex >= state.Acts.Count - 1)
        {
            using (new NetLoadingHandle(__instance.NetService))
            {
                __instance.EnterAct(0);
            }
            
            Traverse.Create(state?.Act.AllAncients)
                .Property<IEnumerable<AncientEventModel>>("AllAncients")
                .Value = [
                ModelDb.AllAncients.ToArray()[
                    EndlessModeRedux.EndlessRngSet.ActRng.NextInt(allAncientSize)]
            ];

            return false;
        }

        if (state != null && EndlessModeRedux.InternalActCount >= state.Acts.Count)
        {
            Traverse.Create(state?.Act.AllAncients)
                .Property<IEnumerable<AncientEventModel>>("AllAncients")
                .Value = [
                ModelDb.AllAncients.ToArray()[
                    EndlessModeRedux.EndlessRngSet.ActRng.NextInt(allAncientSize)]
            ];
        }
        
        Log.Info("Patch EnterNextAct Finished.");
        return true;
    }
}