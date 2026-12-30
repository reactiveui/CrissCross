// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
using ReactiveUI.Primitives.Signals;
#if REACTIVE_SHIM
using AppBarButton = CrissCross.Reactive.WPF.UI.Controls.AppBarButton;
#else
using AppBarButton = CrissCross.WPF.UI.Controls.AppBarButton;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks what the settings popup of the live chart offers and what its editors and actions change.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>Checks each condition that closes the settings popup is needed by itself.</summary>
    /// <param name="isOpen">Whether the popup is open.</param>
    /// <param name="isLeft">Whether the left button changed.</param>
    /// <param name="isPressed">Whether the button went down.</param>
    /// <param name="isPreview">Whether the press is the preview event.</param>
    /// <param name="isInside">Whether the pointer is on the settings button.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, true, true, true, true)]
    [Arguments(false, true, true, true, true)]
    [Arguments(true, false, true, true, true)]
    [Arguments(true, true, false, true, true)]
    [Arguments(true, true, true, false, true)]
    [Arguments(true, true, true, true, false)]
    public async Task ClosesSettings_NeedsEveryCondition(bool isOpen, bool isLeft, bool isPressed, bool isPreview, bool isInside)
    {
        System.Windows.Size size = new(LargestForSettings, LargestForSettings);
        var closes = LiveChart.ClosesSettings(
            isOpen,
            isLeft ? MouseButton.Left : MouseButton.Right,
            isPressed ? MouseButtonState.Pressed : MouseButtonState.Released,
            isPreview ? Mouse.PreviewMouseDownEvent : Mouse.MouseDownEvent,
            size,
            isInside ? default : new Point(LargestForSettings + 1, LargestForSettings + 1));

        await Assert.That(closes).IsEqualTo(isOpen && isLeft && isPressed && isPreview && isInside);
    }
}
