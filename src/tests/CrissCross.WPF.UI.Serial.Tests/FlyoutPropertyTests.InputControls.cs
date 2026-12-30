// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using PasswordBox = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.PasswordBox;
using StackPanel = System.Windows.Controls.StackPanel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Flyout</c>.</summary>
public sealed partial class FlyoutPropertyTests
{
    /// <summary>Verifies showing and hiding drive the open state and the popup events are forwarded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Flyout_OpensAndCloses()
    {
        var flyout = new ProbeFlyout();
        var opened = 0;
        var closed = 0;
        flyout.Opened += (_, _) => opened++;
        flyout.Closed += (_, _) => closed++;
        var type = typeof(Flyout);
        FrameworkElementFactory popup = new(typeof(Popup)) { Name = "PART_Popup" };
        flyout.Template = new(type) { VisualTree = popup };
        _ = flyout.ApplyTemplate();
        flyout.OnApplyTemplate();
        flyout.Show();
        flyout.Show();
        var shown = flyout.IsOpen;
        flyout.Hide();
        flyout.Hide();
        var hidden = !flyout.IsOpen;
        flyout.PopupOpened();
        flyout.Show();
        flyout.PopupClosed();
        flyout.Template = new(type);
        _ = flyout.ApplyTemplate();
        flyout.OnApplyTemplate();
        await Assert.That(shown).IsTrue();
        await Assert.That(hidden).IsTrue();
        await Assert.That(flyout.IsOpen).IsFalse();
        await Assert.That(opened).IsEqualTo(1);
        await Assert.That(closed >= 1).IsTrue();
    }

    /// <summary>A flyout that lets the tests report its popup events.</summary>
    [DebuggerDisplay("ProbeFlyout: {IsOpen}")]
    private sealed class ProbeFlyout : Flyout
    {
        /// <summary>Reports the popup opened.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void PopupOpened() => OnPopupOpened(EventArgs.Empty);

        /// <summary>Reports the popup closed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void PopupClosed() => OnPopupClosed(EventArgs.Empty);
    }
}
