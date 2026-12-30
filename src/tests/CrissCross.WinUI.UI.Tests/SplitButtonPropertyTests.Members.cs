// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using SplitButton = CrissCross.Reactive.WinUI.UI.Controls.SplitButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using SplitButton = CrissCross.WinUI.UI.Controls.SplitButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>SplitButton</c>.</summary>
public sealed partial class SplitButtonPropertyTests
{
    /// <summary>A template that holds only the toggle part.</summary>
    private const string ToggleTemplate =
        "<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' "
        + "xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>"
        + "<ToggleButton x:Name='ToggleButton' /></ControlTemplate>";

    /// <summary>The button is open exactly while the last report said its menu opened, and each change is told once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContextMenuOpenedAndOnContextMenuClosedAndOnIsDropDownOpenChangedAndOnFlyoutChangedCallback_FollowTheMenu() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Bool.Array[1, 8],
            static (_, reports) =>
            {
                using var button = new ProbeButton();
                var changes = 0;
                var open = false;
                foreach (var opened in reports)
                {
                    changes += opened == open ? 0 : 1;
                    open = opened;
                    button.Report(opened);
                }

                button.Flyout = new Microsoft.UI.Xaml.Controls.Flyout();
                return button.IsDropDownOpen == open && button.Changes == changes && button.Flyouts == 1;
            })).IsTrue();

    /// <summary>A split button keeps the toggle part of its template and releases it any number of times.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task SplitButtonToggleButtonAndReleaseTemplateResources_HoldTheTogglePart() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Int[1, 3],
            static (panel, releases) =>
            {
                using var button = new ProbeButton();
                var none = button.Toggle is null;
                button.Release();

                // A test subclass has no XAML type data, so it takes its own template rather than the themed one.
                button.Template = (Microsoft.UI.Xaml.Controls.ControlTemplate)Microsoft.UI.Xaml.Markup.XamlReader.Load(ToggleTemplate);
                _ = ShownSamples.Place(panel, button);
                var part = button.Toggle;
                for (var index = 0; index < releases; index++)
                {
                    button.Release();
                }

                return none && part is not null && ReferenceEquals(button.Toggle, part);
            })).IsTrue();

    /// <summary>The themed template's toggle part follows the drop-down.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task IsDropDownOpen_ChecksTheThemedTogglePart() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Bool.Array[1, 6],
            static (panel, states) =>
            {
                using var button = new SplitButton();
                _ = ShownSamples.Place(panel, button);
                var part = ShownSamples.Descendant<Microsoft.UI.Xaml.Controls.Primitives.ToggleButton>(button);
                foreach (var open in states)
                {
                    button.IsDropDownOpen = open;
                    if (part?.IsChecked != open)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Records what the button is told.</summary>
    private sealed class ProbeButton : SplitButton
    {
        /// <summary>Gets the number of changes of the open state.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the number of flyouts that were passed on.</summary>
        internal int Flyouts { get; private set; }

        /// <summary>Gets the toggle part.</summary>
        internal object? Toggle => SplitButtonToggleButton;

        /// <summary>Releases the handlers of the parts.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Release() => ReleaseTemplateResources();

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

        /// <inheritdoc/>
        protected override void OnIsDropDownOpenChanged(bool currentValue) => Changes++;

        /// <inheritdoc/>
        protected override void OnFlyoutChangedCallback(object? value)
        {
            Flyouts++;
            base.OnFlyoutChangedCallback(value);
        }
    }
}
