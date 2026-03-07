using System;

namespace InfiniteSpire;

public struct InfiniteSpire
{
    public static bool EndlessEnabled = true;
    public static InfiniteSpireRngSet RngSet;
    public static uint InternalActCount = 0;

    public static void initRng(uint seed)
    {
        RngSet = new InfiniteSpireRngSet(seed);
    }
    
}
