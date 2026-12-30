// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using SystemBorder = System.Windows.Controls.Border;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the outline that <c>LayeredButtonOutline</c> draws.</summary>
public sealed class LayeredButtonOutlineTests
{
    /// <summary>The margin the border has before an outline is shown.</summary>
    private const double OldMargin = 7D;

    /// <summary>A hover thickness wide enough to thin.</summary>
    private const double Full = 5D;

    /// <summary>Each outline picks its thickness, and an inset focus outline of one unit also moves the border.</summary>
    /// <param name="kind">The outline.</param>
    /// <param name="hover">The hover thickness of every edge.</param>
    /// <param name="isInset">Whether the outline moves inside the edge.</param>
    /// <param name="expected">The expected thickness of every edge.</param>
    /// <param name="margin">The expected margin of every edge.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ButtonOutlineKind.None, Full, false, 0D, OldMargin)]
    [Arguments(ButtonOutlineKind.Hover, Full, false, Full, OldMargin)]
    [Arguments(ButtonOutlineKind.Focus, Full, false, 3D, OldMargin)]
    [Arguments(ButtonOutlineKind.Focus, Full, true, 3D, 0D)]
    [Arguments(ButtonOutlineKind.Focus, 3D, true, 1D, 1D)]
    public async Task Show_DrawsTheBorderOfTheOutline(ButtonOutlineKind kind, double hover, bool isInset, double expected, double margin)
    {
        var border = new SystemBorder { Margin = new(OldMargin) };
        LayeredButtonOutline.Show(border, kind, new(hover), isInset);
        await Assert.That(border.BorderThickness == new Thickness(expected) && border.Margin == new Thickness(margin)).IsTrue();
    }

    /// <summary>A template without the border is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_WithoutABorder_DoesNothing() =>
        await Assert.That(static () => LayeredButtonOutline.Show((SystemBorder?)null, ButtonOutlineKind.Focus, new(Full), true)).ThrowsNothing();

    /// <summary>A button the pointer left keeps the focus outline only while it has focus.</summary>
    /// <param name="isFocused">Whether the button has focus.</param>
    /// <param name="expected">The expected outline.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, ButtonOutlineKind.Focus)]
    [Arguments(false, ButtonOutlineKind.None)]
    public async Task AfterPointerLeft_FollowsFocus(bool isFocused, ButtonOutlineKind expected) =>
        await Assert.That(LayeredButtonOutline.AfterPointerLeft(isFocused)).IsEqualTo(expected);
}
