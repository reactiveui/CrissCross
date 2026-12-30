// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Compresses data the way the GIF specification describes, without sub-block lengths.</summary>
/// <param name="size">The starting code size.</param>
internal sealed class GifCompressor(int size)
{
    /// <summary>The largest number of codes a GIF table holds.</summary>
    private const int TableSize = 4096;

    /// <summary>The widest code.</summary>
    private const int MaxWidth = 12;

    /// <summary>The number of bits in a byte.</summary>
    private const int ByteBits = 8;

    /// <summary>The codes given to sequences, keyed by their prefix code and last value.</summary>
    private readonly Dictionary<Sequence, int> _codes = [];

    /// <summary>The packed output.</summary>
    private readonly List<byte> _output = [];

    /// <summary>The next unused code. The first two codes past the values are the control codes.</summary>
    private int _next = (1 << size) + 1 + 1;

    /// <summary>The current code width.</summary>
    private int _width = size + 1;

    /// <summary>The bits not yet written.</summary>
    private int _bits;

    /// <summary>The number of bits not yet written.</summary>
    private int _bitCount;

    /// <summary>Gets the code that resets the table.</summary>
    private int ClearCode => 1 << size;

    /// <summary>Compresses data.</summary>
    /// <param name="data">The values to compress. Each must fit the code size.</param>
    /// <param name="size">The starting code size.</param>
    /// <returns>The packed codes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static byte[] Compress(byte[] data, int size) => new GifCompressor(size).Run(data);

    /// <summary>Compresses all the data.</summary>
    /// <param name="data">The values to compress.</param>
    /// <returns>The packed codes.</returns>
    private byte[] Run(byte[] data)
    {
        Emit(ClearCode);
        var prefix = -1;
        foreach (var value in data)
        {
            prefix = Extend(prefix, value);
        }

        Finish(prefix);
        return [.. _output];
    }

    /// <summary>Takes one more value into the current sequence.</summary>
    /// <param name="prefix">The code of the current sequence, or -1 when there is none.</param>
    /// <param name="value">The next value.</param>
    /// <returns>The code of the new current sequence.</returns>
    private int Extend(int prefix, byte value)
    {
        if (prefix < 0)
        {
            return value;
        }

        if (_codes.TryGetValue(new(prefix, value), out var code))
        {
            return code;
        }

        Emit(prefix);
        Define(prefix, value);
        return value;
    }

    /// <summary>Gives the next code to a new sequence.</summary>
    /// <param name="prefix">The code of the sequence it extends.</param>
    /// <param name="value">The value it adds.</param>
    private void Define(int prefix, byte value)
    {
        if (_next >= TableSize)
        {
            return;
        }

        _codes[new(prefix, value)] = _next;
        _next++;

        // The decoder adds an entry one code later than this, so the width grows one entry later too.
        if (_next > (1 << _width) && _width < MaxWidth)
        {
            _width++;
        }
    }

    /// <summary>Writes the last sequence and the stop code.</summary>
    /// <param name="prefix">The code of the last sequence, or -1 when there is no data.</param>
    private void Finish(int prefix)
    {
        if (prefix >= 0)
        {
            Emit(prefix);

            // The decoder adds an entry for the last code, which can widen the stop code.
            if (_next == (1 << _width) && _width < MaxWidth)
            {
                _width++;
            }
        }

        Emit(ClearCode + 1);
        if (_bitCount > 0)
        {
            _output.Add((byte)_bits);
        }
    }

    /// <summary>Packs one code, least significant bit first.</summary>
    /// <param name="code">The code.</param>
    private void Emit(int code)
    {
        _bits |= code << _bitCount;
        _bitCount += _width;
        while (_bitCount >= ByteBits)
        {
            _output.Add((byte)_bits);
            _bits >>= ByteBits;
            _bitCount -= ByteBits;
        }
    }

    /// <summary>A sequence of values, named by the sequence it extends.</summary>
    /// <param name="Prefix">The code of the sequence it extends.</param>
    /// <param name="Value">The value it adds.</param>
    private readonly record struct Sequence(int Prefix, byte Value);
}
