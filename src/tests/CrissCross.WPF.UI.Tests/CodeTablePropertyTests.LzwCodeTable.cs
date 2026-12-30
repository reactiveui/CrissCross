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

/// <summary>Checks <c>CodeTable</c>.</summary>
public sealed class CodeTablePropertyTests
{
    /// <summary>The number of codes a table holds.</summary>
    private const int TableSize = 4096;

    /// <summary>The widest code.</summary>
    private const int WidestCode = 12;

    /// <summary>Verifies only a full width that has codes to spare changes, and by one bit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Widen_AddsABitOnlyWhenTheNextCodeDoesNotFit()
    {
        Gen.Select(Gen.Int[0, TableSize], Gen.Int[1, WidestCode], Drawn.Of).Sample(static (count, width) =>
        {
            var state = new CodeTableState(count, width);
            var expected = width < WidestCode && count >= (1 << width) ? width + 1 : width;
            return LzwDecompressStream.CodeTable.Widen(state) == new CodeTableState(count, expected);
        });

        await Task.CompletedTask;
    }
}
