using HarmonyLib;
using InfiniteSpire.relics;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace InfiniteSpire;

public struct InfiniteSpire
{
    public static Logger Logger { get; } = new ("InfiniteSpire", LogType.Generic);
    public static bool EndlessEnabled = true;
    public static InfiniteSpireRngSet? RngSet { get; private set; }
    public static uint InternalActCount = 0;

    public static void InitRng(string seed)
    {
        RngSet = new InfiniteSpireRngSet(seed);
        Logger.Info($"InfiniteSpire Rng Initialized with {seed}");
    }
}


