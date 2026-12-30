// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Exercises the native child window host on real windows.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed class WindowHostTests
{
    /// <summary>The name of the hosted window.</summary>
    private const string OverlayName = "Overlay";

    /// <summary>The parent window width.</summary>
    private const double ParentWidth = 300;

    /// <summary>The parent window height.</summary>
    private const double ParentHeight = 200;

    /// <summary>Verifies the hosted window is configured as a borderless, visible child and has a handle at once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_NewWindow_IsConfiguredShownAndHasAHandle()
    {
        using var host = new WindowHost<Window>(OverlayName);
        var window = host.Window;
        var name = window.Name;
        var resize = window.ResizeMode;
        var style = window.WindowStyle;
        var taskbar = window.ShowInTaskbar;
        var transparent = window.AllowsTransparency;
        var background = window.Background;
        var border = window.BorderBrush;
        var thickness = window.BorderThickness;
        var visible = window.IsVisible;
        var invalid = host.WindowHandle.IsInvalid;
        host.Close();

        await Assert.That(name).IsEqualTo(OverlayName);
        await Assert.That(resize).IsEqualTo(ResizeMode.NoResize);
        await Assert.That(style).IsEqualTo(WindowStyle.None);
        await Assert.That(taskbar).IsFalse();
        await Assert.That(transparent).IsTrue();
        await Assert.That(background).IsSameReferenceAs(Brushes.Transparent);
        await Assert.That(border).IsSameReferenceAs(Brushes.Transparent);
        await Assert.That(thickness).IsEqualTo(new(0));
        await Assert.That(visible).IsTrue();
        await Assert.That(invalid).IsFalse();
    }

    /// <summary>Verifies a supplied window is the hosted window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_SuppliedWindow_IsHosted()
    {
        var window = new Window();
        using var host = new WindowHost<Window>(string.Empty, window);
        var hosted = host.Window;
        host.Close();

        await Assert.That(hosted).IsSameReferenceAs(window);
    }

    /// <summary>Verifies closing twice, then disposing, is safe.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Close_Repeated_ReleasesTheHandleOnce()
    {
        var host = new WindowHost<Window>(OverlayName);
        host.Close();
        host.Close();
        var closed = host.WindowHandle.IsClosed;
        host.Dispose();

        await Assert.That(closed).IsTrue();
    }

    /// <summary>Verifies a layout pass directly after construction can host the child window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Host_AddedToAShownWindowImmediately_BuildsTheChild()
    {
        var parent = new Window { Width = ParentWidth, Height = ParentHeight };
        parent.Show();
        using var host = new WindowHost<Window>(OverlayName);

        parent.Content = host;
        parent.UpdateLayout();
        WpfTestPump.Drain();
        var built = host.Handle;
        var child = new WindowInteropHelper(host.Window).Handle;
        host.Close();
        parent.Close();

        await Assert.That(built).IsEqualTo(child);
    }

    /// <summary>Verifies building returns the child handle while open and a default handle once closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BuildWindowCore_OpenThenClosed_ReturnsChildThenDefault()
    {
        var parent = new Window();
        HandleRef parentHandle = new(parent, new WindowInteropHelper(parent).EnsureHandle());
        using var host = new ExposedWindowHost();

        var open = host.Build(parentHandle).Handle;
        var expected = new WindowInteropHelper(host.Window).Handle;
        host.Destroy(new(parent, open));
        host.Destroy(parentHandle);
        host.Close();
        var closed = host.Build(parentHandle).Handle;
        host.Destroy(parentHandle);
        parent.Close();

        await Assert.That(open).IsEqualTo(expected);
        await Assert.That(closed).IsEqualTo(IntPtr.Zero);
    }

    /// <summary>Verifies only explicit disposal releases the handle wrapper.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WithoutThenWithDisposing_ReleasesOnlyWhenDisposing()
    {
        var host = new ExposedWindowHost();
        var window = host.Window;

        host.DisposeCore(false);
        var closedByFinalizer = host.WindowHandle.IsClosed;
        host.Dispose();
        var closedByDispose = host.WindowHandle.IsClosed;
        window.Close();

        await Assert.That(closedByFinalizer).IsFalse();
        await Assert.That(closedByDispose).IsTrue();
    }

    /// <summary>Exposes the protected hosting callbacks.</summary>
    private sealed class ExposedWindowHost : WindowHost<Window>
    {
        /// <summary>Initializes a new instance of the <see cref="ExposedWindowHost"/> class.</summary>
        public ExposedWindowHost()
            : base("Exposed")
        {
        }

        /// <summary>Builds the child window.</summary>
        /// <param name="parent">The parent handle.</param>
        /// <returns>The child handle.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public HandleRef Build(HandleRef parent) => BuildWindowCore(parent);

        /// <summary>Runs the destroy callback.</summary>
        /// <param name="handle">The handle.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Destroy(HandleRef handle) => DestroyWindowCore(handle);

        /// <summary>Runs the protected dispose method.</summary>
        /// <param name="disposing">Whether disposal is explicit.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void DisposeCore(bool disposing) => Dispose(disposing);
    }
}
