// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Windows.System;
#if REACTIVE_SHIM
using DynamicScrollBar = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DynamicScrollBar = CrissCross.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>DynamicScrollBar</c>.</summary>
public sealed partial class DynamicScrollBarPropertyTests
{
    /// <summary>The end of the range.</summary>
    private const double Top = 100D;

    /// <summary>A scroll takes over the position inside the range and is announced once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrolledAndSetPointerOver_TakeOverTheScroll() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[0, 100], Gen.Bool, Drawn.Of),
            static (_, input) =>
            {
                var (value, over) = input;
                var bar = new DynamicScrollBar { Maximum = Top };
                var scrolled = 0;
                bar.Scroll += (_, _) => scrolled++;
                DynamicScrollBar.SetPointerOver(bar, over);
                DynamicScrollBar.Scrolled(bar, value, null!);
                return scrolled == 1 && DoubleComparison.AreClose(bar.Value, value);
            })).IsTrue();
}
