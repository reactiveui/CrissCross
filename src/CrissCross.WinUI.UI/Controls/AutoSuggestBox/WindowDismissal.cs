// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Runs an action when a window moves or changes size, or the input focus leaves its content.</summary>
/// <remarks>
/// The focus of the content island is followed, which works for any window. An input activation listener would also report
/// deactivation, but getting one lets Microsoft.UI.Input.dll stop the process when that window closes later.
/// </remarks>
internal sealed class WindowDismissal
{
    /// <summary>The root of the window content.</summary>
    private readonly XamlRoot _root;

    /// <summary>The action to run.</summary>
    private readonly Action _dismiss;

    /// <summary>The action to run when the input focus leaves.</summary>
    private readonly Action _focusLeft;

    /// <summary>The frame of the window, if it has one of its own.</summary>
    private readonly AppWindow? _appWindow;

    /// <summary>The input focus of the content, if the content is on an island.</summary>
    private readonly InputFocusController? _focus;

    /// <summary>Initializes a new instance of the <see cref="WindowDismissal"/> class.</summary>
    /// <param name="root">The root of the window content.</param>
    /// <param name="dismiss">The action to run when the window moves or changes size.</param>
    /// <param name="focusLeft">The action to run when the input focus leaves the content.</param>
    internal WindowDismissal(XamlRoot root, Action dismiss, Action focusLeft)
        : this(root, FindFocus(root), FindAppWindow(root), dismiss, focusLeft)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="WindowDismissal"/> class with what it watches.</summary>
    /// <param name="root">The root of the window content.</param>
    /// <param name="focus">The input focus of the content, or null when there is none to follow.</param>
    /// <param name="appWindow">The frame of the window, or null when there is none to follow.</param>
    /// <param name="dismiss">The action to run when the window moves or changes size.</param>
    /// <param name="focusLeft">The action to run when the input focus leaves the content.</param>
    internal WindowDismissal(XamlRoot root, InputFocusController? focus, AppWindow? appWindow, Action dismiss, Action focusLeft)
    {
        _focusLeft = focusLeft;
        _root = root;
        _dismiss = dismiss;
        _focus = focus;
        _appWindow = appWindow;
        _root.Changed += OnRootChanged;
        _focus?.LostFocus += OnIslandLostFocus;
        _appWindow?.Changed += OnWindowChanged;
    }

    /// <summary>Stops watching the window.</summary>
    internal void Stop()
    {
        _root.Changed -= OnRootChanged;
        _focus?.LostFocus -= OnIslandLostFocus;
        _appWindow?.Changed -= OnWindowChanged;
    }

    /// <summary>Runs the action for a change that moved the window or its edges.</summary>
    /// <param name="moved">Whether the window moved.</param>
    /// <param name="resized">Whether the window changed its size.</param>
    internal void OnFrameChanged(bool moved, bool resized)
    {
        if (!moved && !resized)
        {
            return;
        }

        _dismiss();
    }

    /// <summary>Finds the input focus of the content.</summary>
    /// <param name="root">The root of the window content.</param>
    /// <returns>The input focus, or null when the content is on no island.</returns>
    [ExcludeFromCodeCoverage]
    private static InputFocusController? FindFocus(XamlRoot root) =>
        root.ContentIsland is { } island ? InputFocusController.GetForIsland(island) : null;

    /// <summary>Finds the frame of the window.</summary>
    /// <param name="root">The root of the window content.</param>
    /// <returns>The frame, or null when the content has none of its own.</returns>
    [ExcludeFromCodeCoverage]
    private static AppWindow? FindAppWindow(XamlRoot root) =>
        root.ContentIslandEnvironment is { } environment ? AppWindow.GetFromWindowId(environment.AppWindowId) : null;

    /// <summary>Runs the action after the content changes size.</summary>
    /// <param name="sender">The root of the window content.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRootChanged(XamlRoot sender, XamlRootChangedEventArgs args) => _dismiss();

    /// <summary>Runs the action after the window moves.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnWindowChanged(AppWindow sender, AppWindowChangedEventArgs args) =>
        OnFrameChanged(args.DidPositionChange, args.DidSizeChange);

    /// <summary>Runs the action after the input focus leaves the content, for another window for example.</summary>
    /// <param name="sender">The input focus of the content.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnIslandLostFocus(InputFocusController sender, FocusChangedEventArgs args) => _focusLeft();
}
