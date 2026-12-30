// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the column width limits over many widths.</summary>
public sealed class GridViewColumnWidthsPropertyTests
{
    /// <summary>The largest generated width.</summary>
    private const int LargestWidth = 500;

    /// <summary>Verifies each width ends inside its limits, and the narrowest wins when the limits cross.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_HoldsEachWidthBetweenItsLimits()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var width = Gen.Int[0, LargestWidth];
            Gen.Select(width, width, width, Drawn.Of).Sample(
                static (current, narrowest, widest) =>
                {
                    var column = new GridViewColumn { Width = current, MinWidth = narrowest, MaxWidth = widest };
                    GridViewColumnWidths.Update([column]);
                    return Math.Abs(column.Width - Math.Max(narrowest, Math.Min(current, widest))) < double.Epsilon;
                },
                threads: 1);
            return true;
        }
    }
}
