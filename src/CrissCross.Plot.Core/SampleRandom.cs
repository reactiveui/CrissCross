// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>
/// The number generator behind sample data: xoshiro256** 1.0 by Blackman and Vigna, with its four words of state filled
/// by SplitMix64 from the seed. A seed gives the same numbers on every runtime. It is not for secrets.
/// </summary>
internal sealed class SampleRandom
{
    /// <summary>The step SplitMix64 adds to its counter.</summary>
    private const ulong Increment = 0x9E3779B97F4A7C15;

    /// <summary>The first SplitMix64 multiplier.</summary>
    private const ulong FirstMix = 0xBF58476D1CE4E5B9;

    /// <summary>The second SplitMix64 multiplier.</summary>
    private const ulong SecondMix = 0x94D049BB133111EB;

    /// <summary>The first SplitMix64 shift.</summary>
    private const int FirstShift = 30;

    /// <summary>The second SplitMix64 shift.</summary>
    private const int SecondShift = 27;

    /// <summary>The last SplitMix64 shift.</summary>
    private const int LastShift = 31;

    /// <summary>The multiplier applied to the second word before it is turned.</summary>
    private const ulong Scramble = 5;

    /// <summary>How far the scrambled word is turned.</summary>
    private const int ScrambleTurn = 7;

    /// <summary>The multiplier applied after the turn.</summary>
    private const ulong Finish = 9;

    /// <summary>The shift of the state update.</summary>
    private const int UpdateShift = 17;

    /// <summary>The turn of the state update.</summary>
    private const int UpdateTurn = 45;

    /// <summary>The number of bits in a word.</summary>
    private const int WordBits = 64;

    /// <summary>The number of bits a double keeps exactly.</summary>
    private const int DoubleBits = 53;

    /// <summary>The number of bits in half a word.</summary>
    private const int HalfWordBits = 32;

    /// <summary>The four words of state, replaced whole by each draw.</summary>
    private SampleRandomState _state;

    /// <summary>Initializes a new instance of the <see cref="SampleRandom"/> class from a seed.</summary>
    /// <param name="seed">The seed.</param>
    internal SampleRandom(int seed)
    {
        var counter = unchecked((ulong)seed);
        _state = new(SplitMix(ref counter), SplitMix(ref counter), SplitMix(ref counter), SplitMix(ref counter));
    }

    /// <summary>Initializes a new instance of the <see cref="SampleRandom"/> class from its four words of state.</summary>
    /// <param name="first">The first word.</param>
    /// <param name="second">The second word.</param>
    /// <param name="third">The third word.</param>
    /// <param name="fourth">The fourth word. The four must not all be zero.</param>
    internal SampleRandom(ulong first, ulong second, ulong third, ulong fourth) => _state = new(first, second, third, fourth);

    /// <summary>Takes the next SplitMix64 number.</summary>
    /// <param name="counter">The counter, which is moved on.</param>
    /// <returns>The number.</returns>
    internal static ulong SplitMix(ref ulong counter)
    {
        unchecked
        {
            counter += Increment;
            var mixed = counter;
            mixed = (mixed ^ (mixed >> FirstShift)) * FirstMix;
            mixed = (mixed ^ (mixed >> SecondShift)) * SecondMix;
            return mixed ^ (mixed >> LastShift);
        }
    }

    /// <summary>Takes the next 64 bits.</summary>
    /// <returns>The bits.</returns>
    internal ulong NextBits()
    {
        unchecked
        {
            var (first, second, third, fourth) = _state;
            var result = Turn(second * Scramble, ScrambleTurn) * Finish;
            var shifted = second << UpdateShift;
            third ^= first;
            fourth ^= second;
            second ^= third;
            first ^= fourth;
            third ^= shifted;
            _state = new(first, second, third, Turn(fourth, UpdateTurn));
            return result;
        }
    }

    /// <summary>Takes a number from 0 up to, but not including, 1.</summary>
    /// <returns>The number.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal double NextDouble() => (NextBits() >> (WordBits - DoubleBits)) * (1D / (1UL << DoubleBits));

    /// <summary>Takes a number from 0 up to, but not including, <see cref="int.MaxValue"/>.</summary>
    /// <returns>The number.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal int Next() => Next(0, int.MaxValue);

    /// <summary>Takes a number from 0 up to, but not including, a bound.</summary>
    /// <param name="maximum">The bound. A bound of 0 gives 0.</param>
    /// <returns>The number.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The bound is negative.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal int Next(int maximum) => Next(0, maximum);

    /// <summary>Takes a number from a lower bound up to, but not including, an upper bound.</summary>
    /// <param name="minimum">The lower bound.</param>
    /// <param name="maximum">The upper bound. Equal bounds give that value.</param>
    /// <returns>The number.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The lower bound is above the upper bound.</exception>
    internal int Next(int minimum, int maximum)
    {
        if (minimum > maximum)
        {
            throw new ArgumentOutOfRangeException(nameof(maximum), maximum, "The upper bound is below the lower bound.");
        }

        // The high half of the draw scaled by the width of the range spreads it evenly enough for sample data.
        var width = (ulong)((long)maximum - minimum);
        var draw = NextBits() >> HalfWordBits;
        return (int)(minimum + (long)((draw * width) >> HalfWordBits));
    }

    /// <summary>Turns a word left, carrying the bits that fall off back in on the right.</summary>
    /// <param name="value">The word.</param>
    /// <param name="bits">How far to turn.</param>
    /// <returns>The turned word.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong Turn(ulong value, int bits) => (value << bits) | (value >> (WordBits - bits));

    /// <summary>The four words of state of the generator.</summary>
    /// <param name="First">The first word.</param>
    /// <param name="Second">The second word.</param>
    /// <param name="Third">The third word.</param>
    /// <param name="Fourth">The fourth word.</param>
    private readonly record struct SampleRandomState(ulong First, ulong Second, ulong Third, ulong Fourth);
}
