// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using ReactiveUI;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The behavior the navigation user controls share.</summary>
internal static class NavigationUserControls
{
    /// <summary>The metadata of the back navigation setting.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata NavigateBackIsEnabledMetadata() => new(true, OnNavigateBackIsEnabledChanged);

    /// <summary>The metadata of the transition.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata TransitionMetadata() => new(TransitionType.Fade, OnTransitionChanged);

    /// <summary>Creates the host when the control loads.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">The event data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void OnLoaded(object sender, RoutedEventArgs e) =>
        EnsureHost((UserControl)sender, (INavigationUserControlHost)sender);

    /// <summary>Creates the host if needed, uses it as content if the slot is empty, and registers it as the main host.</summary>
    /// <param name="control">The control.</param>
    /// <param name="host">The same control.</param>
    internal static void EnsureHost(UserControl control, INavigationUserControlHost host)
    {
        var frame = host.NavigationFrame ?? new ViewModelRoutedViewHost
        {
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch,
            HostName = control.Name,
            NavigateBackIsEnabled = host.NavigateBackIsEnabled,
            Transition = host.Transition,
        };
        host.NavigationFrame = frame;

        // Adopt as content if none set by the consumer
        control.Content ??= frame;

        host.SetMainNavigationHost(frame);
    }

    /// <summary>Passes a change to the back navigation setting to the host once it exists.</summary>
    /// <param name="d">The control whose setting changed.</param>
    /// <param name="e">The property change containing the new setting, which may be null.</param>
    internal static void OnNavigateBackIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (((INavigationUserControlHost)d).NavigationFrame is not { } frame)
        {
            return;
        }

        frame.NavigateBackIsEnabled = (bool?)e.NewValue;
    }

    /// <summary>Passes a change to the transition to the host once it exists.</summary>
    /// <param name="d">The control whose transition changed.</param>
    /// <param name="e">The property change containing the new transition.</param>
    private static void OnTransitionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (((INavigationUserControlHost)d).NavigationFrame is not { } frame)
        {
            return;
        }

        frame.Transition = (TransitionType)e.NewValue;
    }
}
