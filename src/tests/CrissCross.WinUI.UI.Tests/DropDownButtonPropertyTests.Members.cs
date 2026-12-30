// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using DropDownButton = CrissCross.Reactive.WinUI.UI.Controls.DropDownButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DropDownButton = CrissCross.WinUI.UI.Controls.DropDownButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>DropDownButton</c>.</summary>
public sealed partial class DropDownButtonPropertyTests
{
    /// <summary>The button is open exactly while the last report said its menu opened, and each change is told once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContextMenuOpenedAndOnContextMenuClosedAndOnIsDropDownOpenChanged_FollowTheMenu() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Bool.Array[1, 8],
            static (_, reports) =>
            {
                var button = new ProbeButton();
                var changes = 0;
                var open = false;
                foreach (var opened in reports)
                {
                    changes += opened == open ? 0 : 1;
                    open = opened;
                    button.Report(opened);
                }

                return button.IsDropDownOpen == open && button.Changes == changes;
            })).IsTrue();

    /// <summary>Each new flyout is passed on, and a click without one leaves the button closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnFlyoutChangedCallbackAndOnClick_UseTheFlyout() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[1, 4],
            static (_, count) =>
            {
                var button = new ProbeButton();
                var given = new List<object?>();
                for (var index = 0; index < count; index++)
                {
                    var flyout = new Microsoft.UI.Xaml.Controls.Flyout();
                    given.Add(flyout);
                    button.Flyout = flyout;
                }

                button.Flyout = null;
                given.Add(null);
                button.Press();
                return !button.IsDropDownOpen && button.Flyouts.Count == given.Count && ReferenceEquals(button.Flyouts[0], given[0]);
            })).IsTrue();

    /// <summary>Records what the button is told.</summary>
    private sealed class ProbeButton : DropDownButton
    {
        /// <summary>Gets the number of changes of the open state.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the flyouts that were passed on.</summary>
        internal List<object?> Flyouts { get; } = [];

        /// <summary>Reports that the menu opened or closed.</summary>
        /// <param name="opened">Whether it opened.</param>
        internal void Report(bool opened)
        {
            if (opened)
            {
                OnContextMenuOpened(this, this);
            }
            else
            {
                OnContextMenuClosed(this, this);
            }
        }

        /// <summary>Clicks the button.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnClick();

        /// <inheritdoc/>
        protected override void OnIsDropDownOpenChanged(bool currentValue) => Changes++;

        /// <inheritdoc/>
        protected override void OnFlyoutChangedCallback(object? value)
        {
            Flyouts.Add(value);
            base.OnFlyoutChangedCallback(value);
        }
    }
}
