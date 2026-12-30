// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using SpacingMode = CrissCross.Reactive.WinUI.UI.Controls.SpacingMode;
using WrapRows = CrissCross.Reactive.WinUI.UI.Controls.WrapRows;
#else
using SpacingMode = CrissCross.WinUI.UI.Controls.SpacingMode;
using WrapRows = CrissCross.WinUI.UI.Controls.WrapRows;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>WrapRows</c> over generated sizes.</summary>
public sealed class WrapRowsPropertyTests
{
    /// <summary>The longest generated row.</summary>
    private const int Longest = 2000;

    /// <summary>The largest generated item.</summary>
    private const int LongestItem = 300;

    /// <summary>The most generated items in a row.</summary>
    private const int MostItems = 20;

    /// <summary>The allowed rounding error.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>An offset is always inside the content, and an offset that already is stays.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ClampOffset_IsInsideTheContent()
    {
        Gen.Select(Gen.Int[-Longest, Longest], Gen.Int[0, Longest], Gen.Int[0, Longest], Drawn.Of).Sample(static (offset, viewport, extent) =>
        {
            var last = Math.Max(0, extent - viewport);
            var clamped = WrapRows.ClampOffset(offset, viewport, extent);

            return clamped >= 0D && clamped <= last && (offset < 0 || offset > last || Math.Abs(clamped - offset) < Tolerance);
        });
        await Task.CompletedTask;
    }

    /// <summary>A row of real items holds as many as fit, and one when not even one fits.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ItemsPerRow_HoldsAsManyAsFit()
    {
        Gen.Select(Gen.Int[0, Longest], Gen.Int[1, LongestItem], Gen.Int[0, MostItems], Drawn.Of).Sample(static (width, item, count) =>
        {
            var perRow = WrapRows.ItemsPerRow(width, item, count);

            return perRow == Math.Max(1, width / item);
        });
        await Task.CompletedTask;
    }

    /// <summary>Items and gaps never take more than a row that holds them, and a filling mode uses all of it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Spacing_NeverOverflowsTheRow()
    {
        Gen.Select(Gen.Enum<SpacingMode>(), Gen.Int[1, LongestItem], Gen.Int[1, MostItems], Gen.Int[0, Longest], Drawn.Of).Sample(
            static (mode, item, perRow, extra) =>
            {
                double width = (item * perRow) + extra;
                var spacing = WrapRows.Spacing(mode, width, item, perRow);
                var total = spacing.Outer + spacing.Outer + (spacing.Inner * (perRow - 1)) + (item * perRow);
                var fills = mode is SpacingMode.Uniform or SpacingMode.StartAndEndOnly
                    || (mode == SpacingMode.BetweenItemsOnly && perRow > 1);

                return total <= width + Tolerance && (!fills || Math.Abs(total - width) < Tolerance);
            });
        await Task.CompletedTask;
    }
}
