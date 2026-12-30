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

    /// <summary>More additions than the table holds.</summary>
    private const int MostAdditions = 4200;

    /// <summary>The number of codes a table holds.</summary>
    private const int TableSize = 4096;

    /// <summary>The widest code.</summary>
    private const int WidestCode = 12;

    /// <summary>The number of generated cases.</summary>
    private const int Cases = 50;

    /// <summary>Verifies each addition takes the next code until the table is full, widening as codes stop fitting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_FollowsTheModel()
    {
        Gen.Select(Gen.Int[1, LargestCodeSize], Gen.Int[0, MostAdditions], Drawn.Of).Sample(
            static (size, additions) =>
            {
                var table = LzwDecompressStream.CodeTable.CreateEntries(size);
                var state = LzwDecompressStream.CodeTable.Reset(size);
                var count = (1 << size) + 1 + 1;
                var width = size + 1;
                for (var i = 0; i < additions; i++)
                {
                    var sequence = new LzwDecompressStream.Sequence([(byte)i], false, false);
                    state = LzwDecompressStream.CodeTable.Add(table, state, sequence);
                    if (count < TableSize)
                    {
                        if (table[count] != sequence)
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

    /// <summary>Verifies a new table holds each value and the two control codes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateEntries_HoldsEachValueAndTheControlCodes()
    {
        Gen.Int[1, LargestCodeSize].Sample(
            static size =>
            {
                var table = LzwDecompressStream.CodeTable.CreateEntries(size);
                var values = 1 << size;
                for (var i = 0; i < values; i++)
                {
                    if (table[i].Bytes is not [var value] || value != (byte)i)
                    {
                        return false;
                    }
                }

                return table.Length == TableSize
                    && table[values] == LzwDecompressStream.Sequence.ClearCode
                    && table[values + 1] == LzwDecompressStream.Sequence.StopCode
                    && LzwDecompressStream.CodeTable.Reset(size) == new CodeTableState(values + 1 + 1, size + 1);
            },
            iter: Cases);

        await Task.CompletedTask;
    }
}
