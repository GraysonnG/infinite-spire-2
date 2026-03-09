using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Random;

namespace InfiniteSpire;

public class InfiniteSpireRngSet
{
    private readonly Dictionary<InfiniteSpireRngType, Rng> _rngs = new Dictionary<InfiniteSpireRngType, Rng>();
    private string StringSeed { get; }
    public uint Seed { get; }

    public Rng ActRng => GetRng(InfiniteSpireRngType.ActRng);
    
    public InfiniteSpireRngSet(string seed)
    {
        StringSeed = seed;
        Seed = (uint) StringHelper.GetDeterministicHashCode(seed);
        foreach (var rngType in Enum.GetValues<InfiniteSpireRngType>())
            _rngs[rngType] = CreateRng(rngType);
    }

    private Rng CreateRng(InfiniteSpireRngType rngType)
    {
        return new Rng(Seed, StringHelper.SnakeCase(rngType.ToString()));
    }

    private Rng GetRng(InfiniteSpireRngType rngType) => _rngs[rngType];
}
