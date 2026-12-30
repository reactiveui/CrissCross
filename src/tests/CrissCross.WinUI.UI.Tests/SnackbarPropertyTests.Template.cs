// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.Snackbar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.Snackbar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the states of a templated <c>Snackbar</c>.</summary>
public sealed partial class SnackbarPropertyTests
{
    /// <summary>The state of a shown snackbar.</summary>
    private const string ShownState = "Shown";

    /// <summary>A snackbar templated while it is shown shows itself, and the close button follows its setting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_EntersTheStatesOfTheSettings() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of),
            static (panel, settings) =>
            {
                var (shown, closable) = settings;
                var bar = new Subject(new()) { IsShown = shown, IsCloseButtonEnabled = closable };
                _ = ShownSamples.Place(panel, bar);
                var visibility = ShownSamples.State(bar, ShownState, "Hidden");
                return (visibility == ShownState) == shown
                    && ShownSamples.State(bar, "CloseButtonVisible", "CloseButtonCollapsed") == (closable ? "CloseButtonVisible" : "CloseButtonCollapsed");
            })).IsTrue();
}
