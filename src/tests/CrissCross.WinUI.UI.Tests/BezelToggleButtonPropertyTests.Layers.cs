// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.BezelToggleButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.BezelToggleButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the layers and the focus outline of <c>BezelToggleButton</c>.</summary>
public sealed partial class BezelToggleButtonPropertyTests
{
    /// <summary>Every layer setting is read back through the contract and its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius1AndCornerRadius2AndFocusBorderThicknessAndFocusBrushAndGlareBrushAndMinorBorderBrush1AndMinorBorderThickness1_AreKept() =>
        await Assert.That(await LayeredChecks.KeepsTheSettings(
            static () => new Subject(),
            new(
                Subject.CornerRadius1Property,
                Subject.CornerRadius2Property,
                Subject.FocusBorderThicknessProperty,
                Subject.FocusBrushProperty,
                Subject.GlareBrushProperty,
                Subject.MinorBorderBrush1Property,
                Subject.MinorBorderThickness1Property))).IsTrue();

    /// <summary>The template part draws the outline while the button has the focus, and nothing without it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplateAndOnGotFocusAndOnLostFocus_DrawTheOutlineOfTheFocus() =>
        await Assert.That(await LayeredChecks.FollowsTheFocus(static () => new Subject { Content = "layered" }, true)).IsEqualTo(string.Empty);
}
