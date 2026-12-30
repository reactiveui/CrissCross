// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Animations;
#else
using CrissCross.WinUI.UI.Animations;
#endif
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The behaviour that the navigation user controls share.</summary>
internal static class NavigationUserControls
{
    /// <summary>The length of the animation that shows a view, in milliseconds.</summary>
    private const double TransitionMilliseconds = 300D;

    /// <summary>Creates the metadata of the back navigation property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata NavigateBackIsEnabledMetadata() => new(true, OnNavigateBackIsEnabledChanged);

    /// <summary>Creates the host when the control loads.</summary>
    /// <param name="sender">The control, which is a <see cref="UserControl"/> and an <see cref="INavigationUserControlHost"/>.</param>
    /// <param name="e">The event data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void OnLoaded(object sender, RoutedEventArgs e) =>
        EnsureHost((UserControl)sender, (INavigationUserControlHost)sender);

    /// <summary>Creates the host if needed, uses it as content if the slot is empty, and registers it as the main host.</summary>
    /// <param name="control">The control that shows the host.</param>
    /// <param name="host">The navigation members of the same control.</param>
    internal static void EnsureHost(UserControl control, INavigationUserControlHost host)
    {
        var frame = host.NavigationFrame ?? CreateHost(control, host);
        host.NavigationFrame = frame;

        // Use the host as content if the consumer set none.
        control.Content ??= frame;

        host.SetMainNavigationHost(frame);
    }

    /// <summary>Passes a change to the back navigation setting to the host once it exists.</summary>
    /// <param name="d">The control whose setting changed.</param>
    /// <param name="e">The property change containing the new setting, which may be null.</param>
    internal static void OnNavigateBackIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not INavigationUserControlHost { NavigationFrame: { } frame })
        {
            return;
        }

        frame.NavigateBackIsEnabled = (bool?)e.NewValue;
    }

    /// <summary>Creates the host with the settings of a control.</summary>
    /// <param name="control">The control that shows the host.</param>
    /// <param name="settings">The navigation members of the same control.</param>
    /// <returns>The host.</returns>
    private static ViewModelRoutedViewHost CreateHost(UserControl control, INavigationUserControlHost settings)
    {
        var host = new ViewModelRoutedViewHost
        {
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch,
            HostName = control.Name,
            NavigateBackIsEnabled = settings.NavigateBackIsEnabled,
        };

        // The control animates each view itself, so the transitions of the host would play twice.
        // A new host always has a collection, which only its declared type allows to be null.
        host.NavigationTransitions!.Clear();
        _ = host.RegisterPropertyChangedCallback(ContentControl.ContentProperty, (_, _) => AnimateView(host, settings.Transition));
        return host;
    }

    /// <summary>Animates the view that the host has just shown.</summary>
    /// <param name="host">The host whose content changed.</param>
    /// <param name="transition">The transition of the control.</param>
    private static void AnimateView(ViewModelRoutedViewHost host, TransitionType transition)
    {
        if (host.Content is not UIElement view || view is INavigationAnimationPreference { AnimatesNavigation: false })
        {
            return;
        }

        var entrance = ViewEntrance.Create(transition, host.ActualWidth, host.ActualHeight);
        EntranceStoryboard.Begin(
            view,
            entrance.OffsetX,
            entrance.OffsetY,
            entrance.Fades,
            TimeSpan.FromMilliseconds(TransitionMilliseconds),
            entrance.Bounces ? new BounceEase { EasingMode = EasingMode.EaseOut } : new CubicEase { EasingMode = EasingMode.EaseOut });
    }
}
