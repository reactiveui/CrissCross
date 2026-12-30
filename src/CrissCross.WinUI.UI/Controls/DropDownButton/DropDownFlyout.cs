// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Opens the flyout of a button below it and reports when it opens and closes.</summary>
/// <param name="owner">The button.</param>
/// <param name="opened">Handles the open event.</param>
/// <param name="closed">Handles the close event.</param>
internal sealed class DropDownFlyout(FrameworkElement owner, EventHandler<object> opened, EventHandler<object> closed)
{
    /// <summary>The values that change.</summary>
    private DropDownFlyoutState _state;

    /// <summary>Checks whether a control shows a flyout.</summary>
    /// <param name="flyout">The flyout.</param>
    /// <param name="presenter">The control in an open popup.</param>
    /// <returns>True if the control has the content or items of the flyout.</returns>
    internal static bool IsPresenter(FlyoutBase? flyout, Control presenter) => flyout switch
    {
        Microsoft.UI.Xaml.Controls.Flyout plain => presenter is ContentControl content && plain.Content is not null && ReferenceEquals(plain.Content, content.Content),
        MenuFlyout { Items.Count: > 0 } menu => presenter is ItemsControl items && items.Items.Contains(menu.Items[0]),
        _ => false,
    };

    /// <summary>Replaces the flyout.</summary>
    /// <param name="value">The new flyout. A null value leaves the button without one.</param>
    internal void Attach(object? value)
    {
        if (_state.Flyout is not null)
        {
            _state.Flyout.Opened -= OnOpened;
            _state.Flyout.Closed -= closed;
        }

        _state = _state with { Flyout = value as FlyoutBase };
        if (_state.Flyout is null)
        {
            return;
        }

        _state.Flyout.Opened += OnOpened;
        _state.Flyout.Closed += closed;
    }

    /// <summary>Opens or closes the flyout.</summary>
    /// <param name="isOpen">Whether the flyout should be open.</param>
    internal void SetIsOpen(bool isOpen)
    {
        if (_state.Flyout is null || _state.Flyout.IsOpen == isOpen)
        {
            return;
        }

        if (!isOpen)
        {
            _state.Flyout.Hide();
            return;
        }

        if (owner.XamlRoot is null)
        {
            return;
        }

        _state.Flyout.ShowAt(owner, new() { Placement = FlyoutPlacementMode.BottomEdgeAlignedLeft });
    }

    /// <summary>Makes the open flyout at least as wide as the button, then reports it.</summary>
    /// <param name="sender">The flyout.</param>
    /// <param name="e">Not used.</param>
    private void OnOpened(object? sender, object e)
    {
        foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(owner.XamlRoot))
        {
            if (popup.Child is not Control presenter || !IsPresenter(_state.Flyout, presenter))
            {
                continue;
            }

            presenter.MinWidth = Math.Max(presenter.MinWidth, owner.ActualWidth);
            break;
        }

        opened(sender, e);
    }
}
