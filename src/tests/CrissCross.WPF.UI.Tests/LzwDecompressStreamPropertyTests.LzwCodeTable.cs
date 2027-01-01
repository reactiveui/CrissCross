// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
using CrissCross.WPF.UI.Controls.Decompression;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>LzwDecompressStream</c>.</summary>
public sealed partial class LzwDecompressStreamPropertyTests
{
    /// <summary>The largest starting code size.</summary>
    private const int LargestCodeSize = 11;

    /// <summary>The bits of a byte.</summary>
    private const int Byte = 8;

    /// <summary>More additions than the table holds.</summary>
    private const int MostAdditions = 4200;

    /// <summary>The number of codes a table holds.</summary>
    private const int TableSize = 4096;

    /// <summary>The widest code.</summary>
    private const int WidestCode = 12;

    /// <summary>The number of generated cases.</summary>
    private const int Cases = 50;

    /// <summary>The most bytes a code is read with room for.</summary>
    private const int MostRoom = 40;

    /// <summary>Verifies each addition takes the next code until the table is full, widening as codes stop fitting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_FollowsTheModel()
    {
        Gen.Select(Gen.Int[1, LargestCodeSize], Gen.Int[0, MostAdditions], Drawn.Of).Sample(
            static (size, additions) =>
            {
                var table = new LzwEntry[TableSize];
                LzwDecompressStream.CodeTable.Fill(table, size);
                var state = LzwDecompressStream.CodeTable.Reset(size);
                var count = (1 << size) + 1 + 1;
                var width = size + 1;
                for (var i = 0; i < additions; i++)
                {
                    var previous = i % (1 << size);
                    state = LzwDecompressStream.CodeTable.Add(table, state, previous, (byte)i);
                    if (count < TableSize)
                    {
                        if (table[count] != new LzwEntry((ushort)previous, 1 + 1, (byte)previous, (byte)i))
                        {
                            return false;
                        }

                        count++;
                        if (count >= (1 << width) && width < WidestCode)
                        {
                            width++;
                        }
                    }

                    if (state.Count != count || state.CodeLength != width)
                    {
                        return false;
                    }
                }

                return true;
            },
            iter: Cases);

        await Task.CompletedTask;
    }

    /// <summary>Verifies a filled table holds each value, and leaves the control codes and the codes after them alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fill_HoldsEachValue()
    {
        Gen.Int[1, LargestCodeSize].Sample(
            static size =>
            {
                var table = new LzwEntry[TableSize];
                LzwDecompressStream.CodeTable.Fill(table, size);
                var values = 1 << size;
                for (var i = 0; i < TableSize; i++)
                {
                    if (table[i] != (i < values ? new LzwEntry(0, 1, (byte)i, (byte)i) : default))
                    {
                        return false;
                    }
                }

                return LzwDecompressStream.CodeTable.Reset(size) == new CodeTableState(values + 1 + 1, size + 1);
            },
            iter: Cases);

        await Task.CompletedTask;
    }

    /// <summary>Verifies any part of a code's bytes is copied, whatever codes it was built from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Copy_GivesThePartThatFits()
    {
        Gen.Select(Gen.Byte.Array[1, MostRoom], Gen.Int[0, MostRoom], Gen.Int[0, MostRoom], Drawn.Of).Sample(static input =>
        {
            var (bytes, start, room) = input;
            var table = new LzwEntry[TableSize];
            LzwDecompressStream.CodeTable.Fill(table, Byte);
            var state = LzwDecompressStream.CodeTable.Reset(Byte);
            var code = (int)bytes[0];
            for (var i = 1; i < bytes.Length; i++)
            {
                var added = state.Count;
                state = LzwDecompressStream.CodeTable.Add(table, state, code, bytes[i]);
                code = added;
            }

            var skipped = start % bytes.Length;
            var output = new byte[room];
            var copied = LzwDecompressStream.CodeTable.Copy(table, code, skipped, output);
            return copied == Math.Min(room, bytes.Length - skipped)
                && output.AsSpan(0, copied).SequenceEqual(bytes.AsSpan(skipped, copied))
                && output.AsSpan(copied).IndexOfAnyExcept((byte)0) < 0;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the copy ends with nothing copied when there is no room, or no byte is left to copy.</summary>
    /// <param name="skipped">The number of bytes to leave out at the start.</param>
    /// <param name="room">The number of bytes there is room for.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 0)]
    [Arguments(1, 0)]
    [Arguments(2, 1)]
    public async Task Copy_WithNothingToGive_CopiesNothing(int skipped, int room)
    {
        var table = new LzwEntry[TableSize];
        LzwDecompressStream.CodeTable.Fill(table, Byte);
        var state = LzwDecompressStream.CodeTable.Reset(Byte);
        _ = LzwDecompressStream.CodeTable.Add(table, state, 1, 1);

        var copied = LzwDecompressStream.CodeTable.Copy(table, state.Count, skipped, new byte[room]);

        await Assert.That(copied).IsEqualTo(0);
    }
}
