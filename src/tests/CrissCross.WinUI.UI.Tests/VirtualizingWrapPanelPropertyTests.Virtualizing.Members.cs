// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using VirtualizingWrapPanel = CrissCross.Reactive.WinUI.UI.Controls.VirtualizingWrapPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using VirtualizingWrapPanel = CrissCross.WinUI.UI.Controls.VirtualizingWrapPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>VirtualizingWrapPanel</c>.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>A change of a layout property keeps the value and leaves the panel usable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnLayoutPropertyChanged_KeepsTheSetting() =>
        await Assert.That(await UiProperty.Sample(
            static () => new VirtualizingWrapPanel(),
            Gen.Enum<Microsoft.UI.Xaml.Controls.Orientation>(),
            static (panel, orientation) =>
            {
                panel.Orientation = orientation;
                return panel.Orientation == orientation;
            })).IsTrue();
}
