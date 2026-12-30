// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Layout;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>What the navigation windows and user controls do with their navigation frame.</summary>
public static class NavigationHosting
{
    /// <summary>The template presenter that receives the frame.</summary>
    private const string PresenterName = "PART_ContentPresenter";

    /// <summary>Settles the owner's host name and creates a stretched frame that carries it.</summary>
    /// <param name="owner">The window or control.</param>
    /// <param name="state">The owner's name state.</param>
    /// <param name="ownerKind">The kind of owner, for a made-up name.</param>
    /// <param name="navigateBackIsEnabled">Whether the frame permits back navigation.</param>
    /// <returns>The frame, not yet registered.</returns>
    public static ViewModelRoutedViewHost CreateFrame(
        Control owner,
        ref NavigationHostNameState state,
        string ownerKind,
        bool? navigateBackIsEnabled)
    {
        ArgumentExceptionHelper.ThrowIfNull(owner);
        var hostName = NavigationHostNaming.Settle(ref state, owner.Name, ownerKind, RuntimeHelpers.GetHashCode(owner));
        var frame = new ViewModelRoutedViewHost
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            HostName = hostName,
            NavigateBackIsEnabled = navigateBackIsEnabled,
        };
        return frame;
    }

    /// <summary>Gives a frame the owner's host name and registers it as the owner's main navigation host.</summary>
    /// <typeparam name="TOwner">The window or control type.</typeparam>
    /// <param name="owner">The window or control.</param>
    /// <param name="frame">The frame.</param>
    /// <param name="state">The owner's name state.</param>
    /// <param name="ownerKind">The kind of owner, for a made-up name.</param>
    public static void Register<TOwner>(TOwner owner, ViewModelRoutedViewHost frame, ref NavigationHostNameState state, string ownerKind)
        where TOwner : Control, ISetNavigation
    {
        ArgumentExceptionHelper.ThrowIfNull(owner);
        ArgumentExceptionHelper.ThrowIfNull(frame);
        var hostName = NavigationHostNaming.Settle(ref state, owner.Name, ownerKind, RuntimeHelpers.GetHashCode(owner));
        frame.HostName = hostName;

        if (string.IsNullOrWhiteSpace(frame.Name))
        {
            frame.Name = hostName;
        }

        owner.SetMainNavigationHost(frame);
    }

    /// <summary>Registers a window's new frame, or passes a changed back navigation setting on to it.</summary>
    /// <typeparam name="TWindow">The window type.</typeparam>
    /// <param name="window">The window.</param>
    /// <param name="change">The property change.</param>
    /// <param name="state">The window's name state.</param>
    public static void ApplyWindowChange<TWindow>(
        TWindow window,
        AvaloniaPropertyChangedEventArgs change,
        ref NavigationHostNameState state)
        where TWindow : Window, INavigationHostWindow
    {
        ArgumentExceptionHelper.ThrowIfNull(window);
        ArgumentExceptionHelper.ThrowIfNull(change);
        if (window.NavigationFrame is not { } frame)
        {
            return;
        }

        if (change.Property == NavigationWindow.NavigationFrameProperty)
        {
            Register(window, frame, ref state, nameof(NavigationWindow));
        }
        else if (change.Property == NavigationWindow.NavigateBackIsEnabledProperty)
        {
            // Avalonia initializes a window in its constructor, so the frame exists before the window's properties are set.
            frame.NavigateBackIsEnabled = window.NavigateBackIsEnabled;
        }
    }

    /// <summary>Puts the frame into the template's empty content presenter.</summary>
    /// <param name="presenter">The presenter being registered.</param>
    /// <param name="frame">The frame, or <see langword="null"/> before it is created.</param>
    public static void Present(ContentPresenter presenter, ViewModelRoutedViewHost? frame)
    {
        ArgumentExceptionHelper.ThrowIfNull(presenter);
        if (presenter.Name != PresenterName || presenter.Content is not null)
        {
            return;
        }

        presenter.Content = frame;
    }
}
