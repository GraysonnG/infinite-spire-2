using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Random;

namespace EndlessModeRedux;

public class EndlessRngSet
{
    private readonly Dictionary<EndlessRngType, Rng> _rngs = new Dictionary<EndlessRngType, Rng>();
    public uint Seed { get; }

    public Rng ActRng => GetRng(EndlessRngType.ActRng);
    
    public EndlessRngSet(uint seed)
    {
        Seed = seed;
        foreach (var endlessRngType in Enum.GetValues<EndlessRngType>())
            _rngs[endlessRngType] = CreateRng(endlessRngType);
    }

    private Rng CreateRng(EndlessRngType rngType)
    {
        return new Rng(Seed, StringHelper.SnakeCase(rngType.ToString()));
    }

    private Rng GetRng(EndlessRngType rngType) => _rngs[rngType];
}