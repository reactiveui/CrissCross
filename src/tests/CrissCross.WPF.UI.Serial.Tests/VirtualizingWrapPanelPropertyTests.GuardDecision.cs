// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif
using GridViewColumn = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.GridViewColumn;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>VirtualizingWrapPanel</c>.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>A measure is skipped only when a bar that shows itself has just hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollBars_SkipAMeasureOnlyWhenOneHides()
    {
        Gen.Select(Gen.Enum<ScrollBarVisibility>(), Gen.Enum<Visibility>(), Gen.Enum<Visibility>(), Drawn.Of).Sample(static (setting, now, before) =>
            VirtualizingWrapPanel.ScrollBarGotHidden(setting, now, before)
            == (setting == ScrollBarVisibility.Auto && now != Visibility.Visible && now != before));
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (valid, vertical, horizontal) =>
            VirtualizingWrapPanel.KeepsSize(valid, vertical, horizontal) == ((!valid && vertical) || horizontal));
        await Task.CompletedTask;
    }
}
