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

/// <summary>Checks <c>DropDownButton</c>.</summary>
public sealed partial class DropDownButtonPropertyTests
{
    /// <summary>Verifies clicking opens the current menu under the button and the menu drives the state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DropDownButton_OpensItsMenu()
    {
        var button = new ProbeDropDown();
        button.Activate();
        var old = new ContextMenu();
        var menu = new ContextMenu();
        button.Flyout = old;
        button.Flyout = menu;
        button.Activate();
        var opened = menu.IsOpen && !old.IsOpen && ReferenceEquals(menu.PlacementTarget, button)
            && menu.Placement == PlacementMode.Bottom;
        menu.IsOpen = false;
        button.MenuOpened();
        var down = button.IsDropDownOpen;
        button.MenuClosed();
        var up = !button.IsDropDownOpen;
        object plain = button;
        button.Flyout = plain;
        button.Activate();
        button.Replace(menu);
        button.Activate();
        menu.IsOpen = false;
        button.Replace(plain);
        await Assert.That(opened && down && up && !menu.IsOpen && button.Changes.Count >= 1 + 1).IsTrue();
    }

    /// <summary>A drop-down button that lets the tests click it.</summary>
    [DebuggerDisplay("ProbeDropDown: {IsDropDownOpen}")]
    private sealed class ProbeDropDown : DropDownButton
    {
        /// <summary>Gets the reported open states.</summary>
        internal List<bool> Changes { get; } = [];

        /// <summary>Clicks the button.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Activate() => OnClick();

        /// <summary>Reports the menu opened.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void MenuOpened() => OnContextMenuOpened(this, new());

        /// <summary>Reports the menu closed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void MenuClosed() => OnContextMenuClosed(this, new());

        /// <summary>Attaches a flyout without going through the property.</summary>
        /// <param name="value">The flyout.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Replace(object value) => OnFlyoutChangedCallback(value);

        /// <inheritdoc/>
        protected override void OnIsDropDownOpenChanged(bool currentValue)
        {
            base.OnIsDropDownOpenChanged(currentValue);
            Changes.Add(currentValue);
        }
    }
}
