// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Interop;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Interop;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>GridViewLayout</c>.</summary>
public sealed class GridViewLayoutPropertyTests
{
    /// <summary>The two halves of a column.</summary>
    private const double Halves = 2D;

    /// <summary>The gap chosen is the number of columns whose middle the pointer has passed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetGapIndex_CountsThePassedMiddles() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, 100].Array[0, 6], Gen.Int[-10, 700], Drawn.Of).Sample(static (lengths, offset) =>
        {
            var widths = Array.ConvertAll(lengths, static length => (double)length);
            var left = 0D;
            var passed = 0;
            foreach (var width in widths)
            {
                if (offset >= left + (width / Halves))
                {
                    passed++;
                }

                left += width;
            }

            var gap = GridViewLayout.GetGapIndex(widths, offset);
            var before = 0D;
            for (var i = 0; i < gap; i++)
            {
                before += widths[i];
            }

            return gap == passed && GridViewLayout.GetGapOffset(widths, gap).CompareTo(before) == 0;
        })).ThrowsNothing();

    /// <summary>A column moved to a gap ends up before what followed the gap.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetTargetIndex_MatchesMovingInAList() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, 5], Gen.Int[0, 6], Drawn.Of).Sample(static (source, gap) =>
        {
            List<int> columns = [0, 1, 2, 3, 4, 5];
            columns.Insert(gap, -1);
            _ = columns.Remove(source);
            return GridViewLayout.GetTargetIndex(source, gap) == columns.IndexOf(-1);
        })).ThrowsNothing();
}
