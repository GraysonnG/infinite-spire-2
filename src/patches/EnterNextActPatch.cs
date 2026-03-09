using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using InfiniteSpire.ancients;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;

namespace InfiniteSpire.patches;

[HarmonyPatch(typeof(RunManager), nameof(RunManager.EnterNextAct))]
public class EnterNextActPatch
{
    [HarmonyPrefix]
    public static bool InterceptNewAct(RunManager __instance, ref Task __result)
    {
        InfiniteSpire.InternalActCount++;
        InfiniteSpire.Logger.Info("Patch EnterNextAct Running...");
        RunState? state = Traverse.Create(__instance)
            .Property<RunState?>("State")
            .Value;

        if (state == null)
        {
            InfiniteSpire.Logger.Info("RunState: state is null. Exiting patch...");
            return true;
        }

        if (InfiniteSpire.EndlessEnabled && state.CurrentActIndex >= state.Acts.Count - 1)
        {
            ResetForInfinite(state);

            __result = __instance.EnterAct(state.CurrentActIndex + 1);
            
            return false;
        }
        
        InfiniteSpire.Logger.Info("Patch EnterNextAct Finished.");
        return true;
    }

    private static void ResetForInfinite(RunState state)
    {
        InfiniteSpire.Logger.Info("Reset For Infinite");
        var unlockState = new UnlockState(state.Players.Select<Player, UnlockState>(
            p => UnlockState.FromSerializable(p.UnlockState.ToSerializable())
        ));
        
        var actSeed = SeedHelper.GetRandomSeed();
        var newActs = ActModel.GetRandomList(actSeed, unlockState, false).ToArray();
        var acts = state.Acts.ToList();
        if (InfiniteSpire.RngSet == null)
        {
            InfiniteSpire.InitRng(actSeed);
        }
        InfiniteSpire.Logger.Info("Reset Rngs.");
        
        for (var i = 0; i < newActs.Length; i++)
        {
            var act = newActs[i].CanonicalInstance.ToMutable();
            var rng = InfiniteSpire.RngSet == null ? state.Rng.UpFront : InfiniteSpire.RngSet.ActRng;
            
            act.GenerateRooms(rng, state.UnlockState, state.Players.Count > 1);
            if (i == 0)
            {
                InfiniteSpire.Logger.Info("Set the ancient to be Avhari");
                // Avhari is the ancient instead of Neow for infinite spire runs.
                Traverse.Create(act)
                    .Field<RoomSet>("_rooms")
                    .Value.Ancient = ModelDb.AncientEvent<Avhari>();
            }
            
            acts.Add(act);
        }

        Traverse.Create(state)
            .Property<IReadOnlyList<ActModel>>("Acts")
            .Value = acts;
    }
}
