// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Layout;

#if REACTIVELIST_REACTIVE
using CoreViewModelRoutedViewHost = CrissCross.Reactive.Avalonia.ViewModelRoutedViewHost;
#else
using CoreViewModelRoutedViewHost = CrissCross.Avalonia.ViewModelRoutedViewHost;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>How the navigation user controls keep a navigation host as their content.</summary>
internal static class NavigationUserControlOperations
{
    /// <summary>The prefix of the generated host names.</summary>
    private const string FallbackPrefix = "NavigationUserControl";

    /// <summary>Records the name asked for, and applies it to a host that already exists.</summary>
    /// <typeparam name="TControl">The type of the control.</typeparam>
    /// <param name="control">The navigation control.</param>
    /// <param name="host">The host, if it has been made.</param>
    /// <param name="state">The state of the control.</param>
    /// <param name="value">The name asked for. A blank name clears it.</param>
    internal static void SetHostName<TControl>(
        TControl control,
        CoreViewModelRoutedViewHost? host,
        ref NavigationUserControlState state,
        string? value)
        where TControl : UserControl, ISetNavigation
    {
        state = state with { HostName = string.IsNullOrWhiteSpace(value) ? null : value };
        if (host is null)
        {
            return;
        }

        Configure(control, host, ref state);
    }

    /// <summary>Names the host and registers it as the main navigation host.</summary>
    /// <typeparam name="TControl">The type of the control.</typeparam>
    /// <param name="control">The navigation control.</param>
    /// <param name="host">The host.</param>
    /// <param name="state">The state of the control.</param>
    internal static void Configure<TControl>(
        TControl control,
        CoreViewModelRoutedViewHost host,
        ref NavigationUserControlState state)
        where TControl : UserControl, ISetNavigation
    {
        var hostName = ResolveHostName(state.HostName, control);
        state = state with { HostName = hostName };
        host.HostName = hostName;

        control.SetMainNavigationHost(host);
    }

    /// <summary>Makes a host named for the control.</summary>
    /// <param name="control">The navigation control.</param>
    /// <param name="state">The state of the control.</param>
    /// <param name="navigateBackIsEnabled">Whether the host may navigate back.</param>
    /// <returns>The new host.</returns>
    internal static CoreViewModelRoutedViewHost CreateHost(
        Control control,
        ref NavigationUserControlState state,
        bool? navigateBackIsEnabled)
    {
        var hostName = ResolveHostName(state.HostName, control);
        state = state with { HostName = hostName };
        return new()
        {
            Name = hostName,
            HostName = hostName,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            NavigateBackIsEnabled = navigateBackIsEnabled,
        };
    }

    /// <summary>Puts the host in the control, and what the control showed before into the host.</summary>
    /// <param name="control">The navigation control.</param>
    /// <param name="host">The host.</param>
    /// <param name="state">The state of the control.</param>
    internal static void MoveContentIntoHost(
        UserControl control,
        CoreViewModelRoutedViewHost host,
        ref NavigationUserControlState state)
    {
        if (ReferenceEquals(control.Content, host))
        {
            return;
        }

        var consumerContent = control.Content;
        state = state with { IsUpdatingContent = true };
        try
        {
            if (consumerContent is not null)
            {
                control.Content = null;
            }

            if (consumerContent is not null && host.Content is null)
            {
                host.Content = consumerContent;
            }

            control.Content = host;
        }
        finally
        {
            state = state with { IsUpdatingContent = false };
        }
    }

    /// <summary>Moves content assigned to the control into its host.</summary>
    /// <param name="control">The navigation control.</param>
    /// <param name="host">The host, if it has been made.</param>
    /// <param name="state">The state of the control.</param>
    /// <param name="newValue">The assigned content.</param>
    internal static void HandleContentChanged(
        UserControl control,
        CoreViewModelRoutedViewHost? host,
        ref NavigationUserControlState state,
        object? newValue)
    {
        if (state.IsUpdatingContent || host is null || ReferenceEquals(newValue, host))
        {
            return;
        }

        state = state with { IsUpdatingContent = true };
        try
        {
            control.Content = null;
            host.Content = newValue;
            control.Content = host;
        }
        finally
        {
            state = state with { IsUpdatingContent = false };
        }
    }

    /// <summary>Marks a control as disposed.</summary>
    /// <param name="disposedValue">Non-zero once disposal has started.</param>
    /// <param name="disposing">Whether managed resources are released.</param>
    /// <returns><see langword="true"/> when this is the first disposal and managed resources are released.</returns>
    internal static bool BeginDispose(ref int disposedValue, bool disposing) =>
        Interlocked.Exchange(ref disposedValue, 1) == 0 && disposing;

    /// <summary>Takes a host off the control and disposes it. The control has already forgotten the host, so clearing the content stays cleared.</summary>
    /// <param name="control">The navigation control.</param>
    /// <param name="host">The host, if it has been made.</param>
    internal static void Release(UserControl control, CoreViewModelRoutedViewHost? host)
    {
        if (ReferenceEquals(control.Content, host))
        {
            control.Content = null;
        }

        host?.Dispose();
    }

    /// <summary>Gets the name a host takes: the one asked for, else the control's, else one made for the control.</summary>
    /// <param name="requested">The name asked for.</param>
    /// <param name="control">The navigation control.</param>
    /// <returns>The name.</returns>
    private static string ResolveHostName(string? requested, Control control)
    {
        if (!string.IsNullOrWhiteSpace(requested))
        {
            return requested!;
        }

        return !string.IsNullOrWhiteSpace(control.Name)
            ? control.Name!
            : $"__crisscross_navhost_{FallbackPrefix}_{RuntimeHelpers.GetHashCode(control):X8}";
    }
}
