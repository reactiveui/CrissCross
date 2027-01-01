// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaWindow = Avalonia.Controls.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>
/// Owns the native Windows UI Automation tree for one window. UI Automation is the Windows interface that screen readers and test tools use.
/// </summary>
[SupportedOSPlatform("windows")]
internal sealed class WindowsAutomationContext : IDisposable
{
    /// <summary>The native focus-changed event identifier.</summary>
    private const int FocusChangedEventId = 20_005;

    /// <summary>The native element-unavailable error.</summary>
    private const int ElementUnavailableError = unchecked((int)0x8004_0201);

    /// <summary>The native element-disabled error.</summary>
    private const int ElementDisabledError = unchecked((int)0x8004_0200);

    /// <summary>The native invalid-argument error.</summary>
    private const int InvalidArgumentError = unchecked((int)0x8007_0057);

    /// <summary>The window supplying coordinates and focus.</summary>
    private readonly AvaloniaWindow _window;

    /// <summary>Stable providers associated with managed peers.</summary>
    private readonly Dictionary<AutomationPeer, WindowsAutomationNode> _nodes = [with(ReferenceEqualityComparer.Instance)];

    /// <summary>The retained native message hook.</summary>
    private readonly Win32Properties.CustomWndProcHookCallback _hook;

    /// <summary>Whether this registration has been released.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="WindowsAutomationContext"/> class.</summary>
    /// <param name="window">The window to expose.</param>
    /// <exception cref="NotSupportedException">The window contains a <see cref="NativeControlHost"/>.</exception>
    /// <exception cref="InvalidOperationException">The caller is not on the UI thread.</exception>
    internal WindowsAutomationContext(AvaloniaWindow window)
    {
        _window = window;
        _hook = OnWindowMessage;
        ValidateNativeHosts(window);
        RootNode = Node(ControlAutomationPeer.CreatePeerForElement(window));
        window.Closed += OnClosed;
        window.AddHandler(InputElement.GotFocusEvent, OnFocusChanged, RoutingStrategies.Bubble);
        Win32Properties.AddWndProcHookCallback(window, _hook);
    }

    /// <summary>Gets the calls this registration makes into Windows.</summary>
    internal WindowsAutomationCalls Calls { get; init; } = new();

    /// <summary>Gets the root provider.</summary>
    internal WindowsAutomationNode RootNode { get; }

    /// <summary>Gets the native handle of the window, or 0 if the window has none.</summary>
    internal nint Handle => ReadHandle(_window.TryGetPlatformHandle());

    /// <summary>Gets a value indicating whether this registration has been released.</summary>
    internal bool IsDisposed => Volatile.Read(ref _disposed) != 0;

    /// <summary>Releases native hooks and managed peer event subscriptions.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => Dispatcher.UIThread.Invoke(Release);

    /// <summary>Gets the native handle a platform handle holds.</summary>
    /// <param name="handle">The platform handle, if the window has one.</param>
    /// <returns>The handle, or 0.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static nint ReadHandle(IPlatformHandle? handle) => handle?.Handle ?? 0;

    /// <summary>Gets the control with the focus.</summary>
    /// <param name="manager">The focus manager, if there is one.</param>
    /// <returns>The control, or <see langword="null"/> when no control has the focus.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Control? FocusedControl(IFocusManager? manager) => manager?.GetFocusedElement() as Control;

    /// <summary>
    /// Determines whether a window message asks for the root provider and can be answered. A window that has gained a native
    /// control host is released and reported instead, so Avalonia's own automation takes over.
    /// </summary>
    /// <param name="context">The registration.</param>
    /// <param name="message">The message identifier.</param>
    /// <param name="longParameter">The second message parameter.</param>
    /// <returns><see langword="true"/> when the root provider answers the message.</returns>
    internal static bool TryAcceptRootRequest(WindowsAutomationContext context, uint message, nint longParameter)
    {
        const uint GetObjectMessage = 0x003D;
        const int UiaRootObjectId = -25;
        if (context.IsDisposed || message != GetObjectMessage || unchecked((int)longParameter) != UiaRootObjectId)
        {
            return false;
        }

        if (!HasNativeHosts(context._window))
        {
            return true;
        }

        context.Release();
        RichTextWindowsAutomation.ReportUnavailable(context._window);
        return false;
    }

    /// <summary>Gets the provider for a peer, and creates it on the first request. Later calls return the same provider. Call this on the UI thread.</summary>
    /// <param name="peer">The managed automation peer.</param>
    /// <returns>The associated provider.</returns>
    /// <exception cref="InvalidOperationException">The caller is not on the UI thread.</exception>
    /// <exception cref="ObjectDisposedException">The registration has been released.</exception>
    internal WindowsAutomationNode Node(AutomationPeer peer)
    {
        Dispatcher.UIThread.VerifyAccess();
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ref var node = ref CollectionsMarshal.GetValueRefOrAddDefault(_nodes, peer, out var exists);
        if (exists)
        {
            return node!;
        }

        node = new(this, peer);
        node.Attach();
        return node;
    }

    /// <summary>Supplies the provider in response to a native UI Automation request.</summary>
    /// <param name="windowHandle">The HWND.</param>
    /// <param name="message">The message identifier.</param>
    /// <param name="wordParameter">The first message parameter.</param>
    /// <param name="longParameter">The second message parameter.</param>
    /// <param name="handled">Whether the framework should skip processing.</param>
    /// <returns>The native UI Automation message result.</returns>
    internal nint OnWindowMessage(nint windowHandle, uint message, nint wordParameter, nint longParameter, ref bool handled)
    {
        if (!TryAcceptRootRequest(this, message, longParameter))
        {
            return 0;
        }

        handled = true;
        return Calls.ReturnProvider(windowHandle, wordParameter, longParameter, RootNode);
    }

    /// <summary>Executes a provider operation on the UI thread.</summary>
    /// <param name="action">The operation.</param>
    /// <exception cref="WindowsAutomationException">The registration has been released, the element is disabled, or an argument is invalid.</exception>
    internal void Invoke(Action action) => _ = Dispatch(action, static action =>
    {
        action();
        return true;
    });

    /// <summary>Executes a provider query on the UI thread.</summary>
    /// <typeparam name="T">The type of value that the query returns.</typeparam>
    /// <param name="query">The query to run.</param>
    /// <returns>The value that the query returns.</returns>
    /// <exception cref="WindowsAutomationException">The registration has been released, the element is disabled, or an argument is invalid.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal T Invoke<T>(Func<T> query) => Dispatch(query, static query => query());

    /// <summary>Converts top-level device-independent bounds to screen pixels.</summary>
    /// <param name="rectangle">The top-level bounds.</param>
    /// <returns>The native screen rectangle.</returns>
    internal WindowsAutomationRect ToScreenRectangle(in Rect rectangle)
    {
        var origin = _window.PointToScreen(rectangle.TopLeft);
        var scale = _window.RenderScaling;
        return new(origin.X, origin.Y, rectangle.Width * scale, rectangle.Height * scale);
    }

    /// <summary>Converts screen pixels to top-level device-independent coordinates.</summary>
    /// <param name="x">The screen horizontal coordinate.</param>
    /// <param name="y">The screen vertical coordinate.</param>
    /// <returns>The point relative to the window.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Point ToRootPoint(double x, double y) => _window.PointToClient(new((int)x, (int)y));

    /// <summary>Finds the focused managed control's automation provider.</summary>
    /// <returns>The focused provider, if any.</returns>
    internal WindowsAutomationNode? GetFocus() => FocusedControl(_window.FocusManager) is { } control
        ? Node(ControlAutomationPeer.CreatePeerForElement(control))
        : null;

    /// <summary>Finds the deepest automation peer under a screen point.</summary>
    /// <param name="x">The screen horizontal coordinate.</param>
    /// <param name="y">The screen vertical coordinate.</param>
    /// <returns>The matching provider.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal WindowsAutomationNode? FromPoint(double x, double y) => FindPeer(RootNode, ToRootPoint(x, y));

    /// <summary>Rejects native islands whose providers cannot be preserved through public APIs.</summary>
    /// <param name="visual">The subtree to validate.</param>
    /// <exception cref="NotSupportedException">The subtree contains a <see cref="NativeControlHost"/>.</exception>
    private static void ValidateNativeHosts(Visual visual)
    {
        if (!HasNativeHosts(visual))
        {
            return;
        }

        throw new NotSupportedException("The rich text Windows automation bridge cannot replace a window containing NativeControlHost. "
            + "Avalonia does not expose the native automation island handle through public APIs.");
    }

    /// <summary>Detects native islands in both realized visuals and pending logical content.</summary>
    /// <param name="visual">The subtree to inspect.</param>
    /// <returns>Whether the subtree contains a native control host.</returns>
    private static bool HasNativeHosts(Visual visual)
    {
        HashSet<Visual> visited = [with(ReferenceEqualityComparer.Instance)];
        Stack<Visual> pending = [];
        pending.Push(visual);
        while (pending.TryPop(out var current))
        {
            if (!visited.Add(current))
            {
                continue;
            }

            if (current is NativeControlHost)
            {
                return true;
            }

            AddVisualChildren(current, pending);
        }

        return false;
    }

    /// <summary>Adds visible and logical child controls to the validation traversal.</summary>
    /// <param name="visual">The parent visual.</param>
    /// <param name="pending">The traversal stack.</param>
    private static void AddVisualChildren(Visual visual, Stack<Visual> pending)
    {
        foreach (var child in visual.GetVisualChildren())
        {
            pending.Push(child);
        }

        // Every visual is also in the logical tree.
        foreach (var child in ((ILogical)visual).GetLogicalChildren())
        {
            if (child is not Visual childVisual)
            {
                continue;
            }

            pending.Push(childVisual);
        }
    }

    /// <summary>Gets the error that a native client is told of for an error of a provider operation.</summary>
    /// <param name="exception">The error.</param>
    /// <returns>The error to report, or <see langword="null"/> when it is not one that a client can act on.</returns>
    private static WindowsAutomationException? Translate(Exception exception) => exception switch
    {
        ElementNotEnabledException => new(exception.Message, ElementDisabledError, exception),
        ArgumentException => new(exception.Message, InvalidArgumentError, exception),
        _ => null,
    };

    /// <summary>Runs an operation at once on the UI thread, and sends it there from any other.</summary>
    /// <typeparam name="TOperation">The type of the operation.</typeparam>
    /// <typeparam name="TResult">The type of its result.</typeparam>
    /// <param name="operation">The operation.</param>
    /// <param name="call">Runs the operation.</param>
    /// <returns>The result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private TResult Dispatch<TOperation, TResult>(TOperation operation, Func<TOperation, TResult> call) =>
        Dispatcher.UIThread.CheckAccess() ? Run(operation, call) : Send(operation, call);

    /// <summary>Runs an operation on the UI thread from another thread. Only this path makes a closure.</summary>
    /// <typeparam name="TOperation">The type of the operation.</typeparam>
    /// <typeparam name="TResult">The type of its result.</typeparam>
    /// <param name="operation">The operation.</param>
    /// <param name="call">Runs the operation.</param>
    /// <returns>The result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private TResult Send<TOperation, TResult>(TOperation operation, Func<TOperation, TResult> call) =>
        Dispatcher.UIThread.Invoke(() => Run(operation, call));

    /// <summary>Runs an operation on this thread.</summary>
    /// <typeparam name="TOperation">The type of the operation.</typeparam>
    /// <typeparam name="TResult">The type of its result.</typeparam>
    /// <param name="operation">The operation.</param>
    /// <param name="call">Runs the operation.</param>
    /// <returns>The result.</returns>
    /// <exception cref="WindowsAutomationException">The registration has been released, the element is disabled, or an argument is invalid.</exception>
    private TResult Run<TOperation, TResult>(TOperation operation, Func<TOperation, TResult> call)
    {
        if (IsDisposed)
        {
            throw new WindowsAutomationException("The automation registration is no longer available.", ElementUnavailableError);
        }

        try
        {
            return call(operation);
        }
        catch (Exception exception) when (Translate(exception) is { } translated)
        {
            throw translated;
        }
    }

    /// <summary>Walks automation children in reverse drawing order for hit testing.</summary>
    /// <param name="node">The subtree provider.</param>
    /// <param name="point">The top-level point.</param>
    /// <returns>The deepest provider containing the point.</returns>
    private WindowsAutomationNode? FindPeer(WindowsAutomationNode node, Point point)
    {
        var children = node.Peer.GetChildren();
        for (var index = children.Count - 1; index >= 0; index--)
        {
            var child = Node(children[index]);
            if (!child.Peer.IsOffscreen() && child.Peer.GetBoundingRectangle().Contains(point))
            {
                // The child holds the point, so the search inside it finds at least the child.
                return FindPeer(child, point);
            }
        }

        return node.Peer.GetBoundingRectangle().Contains(point) ? node : null;
    }

    /// <summary>Releases hooks when the window closes.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="args">The event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnClosed(object? sender, EventArgs args) => Release();

    /// <summary>Announces keyboard focus to native clients.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="args">The focus event.</param>
    private void OnFocusChanged(object? sender, RoutedEventArgs args)
    {
        if (GetFocus() is not { } focused)
        {
            return;
        }

        Calls.RaiseEvent(focused, FocusChangedEventId);
    }

    /// <summary>Releases registration resources on the UI thread.</summary>
    private void Release()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        Win32Properties.RemoveWndProcHookCallback(_window, _hook);
        _window.Closed -= OnClosed;
        _window.RemoveHandler(InputElement.GotFocusEvent, OnFocusChanged);
        foreach (var node in _nodes.Values)
        {
            node.Detach();
        }

        _nodes.Clear();
    }
}
