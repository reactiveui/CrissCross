// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVE_SHIM
using CsCheck;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.Reactive.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>DynamicScrollBar</c>.</summary>
public sealed class DynamicScrollBarPropertyTests
{
    /// <summary>Verifies the scroll bar is interacted with while it is scrolling.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DynamicScrollBar_FollowsScrolling()
    {
        var bar = new ProbeBar { Timeout = 1 };
        bar.IsScrolling = true;
        bar.Enter();
        var active = bar.IsInteracted;
        bar.IsScrolling = false;
        bar.Leave();
        await Assert.That(active && await UiWait.Until(bar, () => !bar.IsInteracted, Ui.DynamicScrollBar.IsInteractedProperty)).IsTrue();
    }

    /// <summary>A scroll bar that accepts pointer moves.</summary>
    [DebuggerDisplay("ProbeBar: {Value}")]
    private sealed class ProbeBar : Ui.DynamicScrollBar
    {
        /// <summary>Moves the pointer in.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Enter() => OnMouseEnter(new(Mouse.PrimaryDevice, 0) { RoutedEvent = MouseEnterEvent });

        /// <summary>Moves the pointer out.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Leave() => OnMouseLeave(new(Mouse.PrimaryDevice, 0) { RoutedEvent = MouseLeaveEvent });
    }
}
