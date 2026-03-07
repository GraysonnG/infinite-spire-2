using System;

namespace EndlessModeRedux;

public struct EndlessModeRedux
{
    public static bool EndlessEnabled = true;
    public static EndlessRngSet EndlessRngSet;
    public static uint InternalActCount = 0;

    public static void initRng(uint seed)
    {
        EndlessRngSet = new EndlessRngSet(seed);
    }
    
}
