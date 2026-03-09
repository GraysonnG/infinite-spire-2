using MegaCrit.Sts2.Core.Logging;

namespace InfiniteSpire;

public struct InfiniteSpire
{
    public static Logger Logger { get; } = new ("InfiniteSpire", LogType.Generic);
    public static bool EndlessEnabled { get; set; } = true;
    public static InfiniteSpireRngSet? RngSet { get; private set; }

    public static void InitRng(string seed)
    {
        RngSet = new InfiniteSpireRngSet(seed);
        Logger.Info($"InfiniteSpire Rng Initialized with {seed}");
    }
}
