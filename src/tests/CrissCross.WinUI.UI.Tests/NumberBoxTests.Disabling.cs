// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what disabling a box does to its clear button.</summary>
public sealed partial class NumberBoxTests
{
    /// <summary>The state that shows the clear button.</summary>
    private const string Visible = "ClearButtonVisible";

    /// <summary>The state that hides the clear button.</summary>
    private const string Collapsed = "ClearButtonCollapsed";

    /// <summary>Disabling a box that shows its clear button takes the button away.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsEnabled_TurnedOffWithAShownClearButton_HidesTheButton()
    {
        var box = new ClearProbe { IsTabStop = false, Template = StateTemplate.Of($"{Visible} {Collapsed}") };
        var shown = false;
        var hidden = false;

        await TestWindow.Show(box, async () =>
        {
            box.Ask();
            shown = ShownSamples.State(box, Visible, Collapsed) == Visible;
            box.IsEnabled = false;
            hidden = await TestWindow.WaitUntil(() => ShownSamples.State(box, Visible, Collapsed) == Collapsed);
        });

        await Assert.That(shown).IsTrue();
        await Assert.That(hidden).IsTrue();
    }

    /// <summary>Asks for the clear button, which only a subclass can do.</summary>
    private sealed class ClearProbe : NumberBox
    {
        /// <summary>Asks for the clear button.</summary>
        internal void Ask() => ShowClearButton = true;
    }
}
