// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Tests;

/// <summary>Holds the sample generator to the published numbers of its two algorithms.</summary>
public sealed class SampleRandomTests
{
    /// <summary>The bound used by the whole number checks.</summary>
    private const int Bound = 100;

    /// <summary>The second word of the published xoshiro256** check state.</summary>
    private const ulong SecondWord = 2;

    /// <summary>The first fraction drawn from seed 1.</summary>
    private const double FirstFraction = 0.7029218331588505;

    /// <summary>The first whole number below the bound drawn from seed 1.</summary>
    private const int FirstBounded = 70;

    /// <summary>The third word of the published xoshiro256** check state.</summary>
    private const ulong ThirdWord = 3;

    /// <summary>The fourth word of the published xoshiro256** check state.</summary>
    private const ulong FourthWord = 4;

    /// <summary>The first SplitMix64 number from a counter of zero.</summary>
    private const ulong FirstSplitMix = 0xE220A8397B1DCDAF;

    /// <summary>The first xoshiro256** numbers from the state 1, 2, 3, 4.</summary>
    private static readonly ulong[] FromSmallState = [11_520, 0, 1_509_978_240, 1_215_971_899_390_074_240];

    /// <summary>The first numbers from seed 0.</summary>
    private static readonly ulong[] FromSeedZero = [11_091_344_671_253_066_420, 13_793_997_310_169_335_082, 1_900_383_378_846_508_768, 7_684_712_102_626_143_532];

    /// <summary>The first numbers from seed 1.</summary>
    private static readonly ulong[] FromSeedOne = [12_966_619_160_104_079_557, 9_600_361_134_598_540_522, 10_590_380_919_521_690_900, 7_218_738_570_589_545_383];

    /// <summary>The first numbers from seed -1.</summary>
    private static readonly ulong[] FromSeedMinusOne = [10_328_197_420_357_168_392, 14_156_678_507_024_973_869, 9_357_971_779_955_476_126, 13_791_585_006_304_312_367];

    /// <summary>Checks the state update against the published check values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NextBits_FollowsXoshiro()
    {
        SampleRandom random = new(1, SecondWord, ThirdWord, FourthWord);

        await Assert.That(Take(random, FromSmallState.Length)).IsEquivalentTo(FromSmallState);
    }

    /// <summary>Checks the seed filler against its published first number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SplitMix_GivesThePublishedNumber()
    {
        var counter = 0UL;

        await Assert.That(SampleRandom.SplitMix(ref counter)).IsEqualTo(FirstSplitMix);
    }

    /// <summary>Checks seeds give the numbers worked out by hand from the two algorithms.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Seeds_GiveFixedNumbers()
    {
        await Assert.That(Take(new(0), FromSeedZero.Length)).IsEquivalentTo(FromSeedZero);
        await Assert.That(Take(new(1), FromSeedOne.Length)).IsEquivalentTo(FromSeedOne);
        await Assert.That(Take(new(-1), FromSeedMinusOne.Length)).IsEquivalentTo(FromSeedMinusOne);
    }

    /// <summary>Checks the fraction and the bounded number made from the first draw of seed 1.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawsFromBits_AreFixed()
    {
        await Assert.That(new SampleRandom(1).NextDouble()).IsEqualTo(FirstFraction);
        await Assert.That(new SampleRandom(1).Next(Bound)).IsEqualTo(FirstBounded);
        await Assert.That(new SampleRandom(1).Next(Bound, Bound + Bound)).IsEqualTo(Bound + FirstBounded);
    }

    /// <summary>Checks a lower bound above the upper one is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Next_BoundsOutOfOrder_AreRefused() =>
        await Assert.That(static () => new SampleRandom(0).Next(1, 0)).Throws<ArgumentOutOfRangeException>();

    /// <summary>Takes several draws.</summary>
    /// <param name="random">The generator.</param>
    /// <param name="count">How many.</param>
    /// <returns>The draws.</returns>
    private static ulong[] Take(SampleRandom random, int count)
    {
        var drawn = new ulong[count];
        for (var i = 0; i < count; i++)
        {
            drawn[i] = random.NextBits();
        }

        return drawn;
    }
}
