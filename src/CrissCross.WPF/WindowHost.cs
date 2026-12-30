// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>Hosts a WPF window as a native child window inside another WPF window.</summary>
/// <typeparam name="TWindow">The type of the window to host.</typeparam>
/// <seealso cref="HwndHost" />
[System.Diagnostics.DebuggerDisplay("WindowHost: {WindowHandle}")]
public class WindowHost<TWindow> : HwndHost
    where TWindow : Window, new()
{
    /// <summary>Selects the window style when updating the native window.</summary>
    private const int GWLSTYLE = -0x10;

    /// <summary>Marks the hosted window as a native child window.</summary>
    private const uint WSCHILD = 0x40000000U;

    /// <summary>Stores the wrapper for the window handle that WPF owns.</summary>
    private readonly WindowSafeHandle _windowHandle = new();

    /// <summary>Initializes a new instance of the <see cref="WindowHost{TWindow}" /> class.</summary>
    /// <param name="name">The name to assign to the new hosted window.</param>
    public WindowHost(string name)
        : this(name, null) { }

    /// <summary>Initializes a new instance of the <see cref="WindowHost{TWindow}"/> class.</summary>
    /// <param name="name">The name to assign to the hosted window.</param>
    /// <param name="window">The window to host, or null to create one.</param>
    /// <remarks>Sets up and shows the window without a frame or taskbar button.</remarks>
    public WindowHost(string name, TWindow? window)
    {
        Window = window ?? new();
        Window.Name = name;
        Window.ResizeMode = ResizeMode.NoResize;
        Window.WindowStyle = WindowStyle.None;
        Window.ShowInTaskbar = false;
        Window.AllowsTransparency = true;
        Window.BorderBrush = Brushes.Transparent;
        Window.BorderThickness = new(0);
        Window.Background = Brushes.Transparent;
        Window.Show();

        // Show creates the native window, so a layout pass right after construction can already host it.
        _windowHandle.Initialize(new WindowInteropHelper(Window).Handle);
        NativeMethods.HideFromAltTab(_windowHandle.GetOpenHandle());
    }

    /// <summary>Gets a safe wrapper around the hosted window handle, which WPF owns.</summary>
    /// <value>
    /// The window handle.
    /// </value>
    public SafeHandle WindowHandle => _windowHandle;

    /// <summary>Gets the hosted child window.</summary>
    public TWindow Window { get; }

    /// <summary>Closes the child window and releases the host's handle wrapper.</summary>
    public void Close()
    {
        Window.Close();
        _windowHandle.Dispose();
    }

    /// <summary>Sets the hosted window's native style and parent so it can appear as a child window.</summary>
    /// <param name="hwndParent">The native handle of the parent window.</param>
    /// <returns>The native child window handle, or a default handle if the host is closed.</returns>
    protected override HandleRef BuildWindowCore(HandleRef hwndParent)
    {
        if (_windowHandle.IsClosed)
        {
            return default;
        }

        _ = NativeMethods.SetWindowLong(_windowHandle.GetOpenHandle(), GWLSTYLE, WSCHILD);
        _ = NativeMethods.SetParent(_windowHandle.GetOpenHandle(), hwndParent.Handle);
        return _windowHandle.CreateHandleRef(this);
    }

    /// <summary>Changes the hosted window's native parent if the supplied handle differs from the hosted window's handle.</summary>
    /// <param name="hwnd">The native handle supplied by the caller.</param>
    protected override void DestroyWindowCore(HandleRef hwnd)
    {
        if (_windowHandle.IsClosed || _windowHandle.Matches(hwnd.Handle))
        {
            return;
        }

        _ = NativeMethods.SetParent(_windowHandle.GetOpenHandle(), hwnd.Handle);
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _windowHandle.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>Provides safe access to a window handle that WPF owns.</summary>
    private sealed class WindowSafeHandle : SafeHandle
    {
        /// <summary>Initializes a new instance of the <see cref="WindowSafeHandle" /> class.</summary>
        public WindowSafeHandle()
            : base(IntPtr.Zero, ownsHandle: true)
        {
        }

        /// <inheritdoc />
        public override bool IsInvalid => handle == IntPtr.Zero;

        /// <summary>Gets the window handle for a native call. WPF owns the window, so there is no reference to hold.</summary>
        /// <returns>The window handle.</returns>
        /// <exception cref="ObjectDisposedException">The wrapper is closed.</exception>
        public IntPtr GetOpenHandle()
        {
            ObjectDisposedExceptionHelper.ThrowIf(IsClosed, this);
            return handle;
        }

        /// <summary>Sets the wrapped handle after WPF creates the hosted window.</summary>
        /// <param name="windowHandle">The WPF-owned window handle.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Initialize(IntPtr windowHandle) => SetHandle(windowHandle);

        /// <summary>Creates a handle reference for the WPF hosting infrastructure.</summary>
        /// <param name="wrapper">The managed object that owns the returned reference.</param>
        /// <returns>The handle reference used exclusively by WPF.</returns>
        public HandleRef CreateHandleRef(object wrapper) => new(wrapper, handle);

        /// <summary>Determines whether this wrapper contains the specified handle.</summary>
        /// <param name="windowHandle">The handle to compare.</param>
        /// <returns><see langword="true"/> when both handles are equal; otherwise, <see langword="false"/>.</returns>
        public bool Matches(IntPtr windowHandle) => handle == windowHandle;

        /// <inheritdoc />
        /// <remarks>WPF destroys the window, so releasing the wrapper does nothing.</remarks>
        protected override bool ReleaseHandle() => true;
    }
}
