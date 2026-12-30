// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Shows elements in a window, so that their templates are applied and their bindings run.</summary>
internal static class TestWindow
{
    /// <summary>The size of the space that an element gets.</summary>
    private const double HostSize = 480D;

    /// <summary>The longest wait for an element to load.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(10);

    /// <summary>
    /// The longest wait for the window to load or to draw a frame. The first window of a test run starts the
    /// compositor, which takes far longer on a busy machine than any later frame.
    /// </summary>
    private static readonly TimeSpan FrameTimeout = TimeSpan.FromMinutes(2);

    /// <summary>The window that shows every element. A closed native window leaves state behind that later tests trip over.</summary>
    private static Window? _window;

    /// <summary>Shows an element, waits until it has loaded, and then runs a check.</summary>
    /// <param name="element">The element to show.</param>
    /// <param name="check">The check to run while the element is on screen.</param>
    /// <returns>The completion of the check.</returns>
    internal static async Task Show(FrameworkElement element, Func<Task> check)
    {
        var window = _window ??= new Window();
        var host = new Microsoft.UI.Xaml.Controls.Grid { Width = HostSize, Height = HostSize };
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        host.Loaded += (_, _) => _ = loaded.TrySetResult();
        host.Children.Add(element);
        var background = new Microsoft.UI.Xaml.Controls.Border { Child = host };
        background.Background = (Brush)Application.Current.Resources["SolidBackgroundFillColorBaseBrush"];
        window.Content = background;
        window.Activate();
        try
        {
            await loaded.Task.WaitAsync(FrameTimeout);
            host.UpdateLayout();
            await WaitForFrame();
            await check();
            await WaitForFrame();
        }
        finally
        {
            // Popups close while their root is still live. A popup left open would outlive its content.
            try
            {
                await ClosePopups(host.XamlRoot);
            }
            finally
            {
                host.Children.Clear();
                window.Content = null;
            }

            // Unloaded arrives after the tree changed, and releases what the element registered.
            await WaitForFrame();
        }
    }

    /// <summary>Shows an element and runs a check without waits.</summary>
    /// <param name="element">The element to show.</param>
    /// <param name="check">The check to run while the element is on screen.</param>
    /// <returns>The completion of the check.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Task Show(FrameworkElement element, Action check) =>
        Show(
            element,
            () =>
            {
                check();
                return Task.CompletedTask;
            });

    /// <summary>Finds an element in the visual tree by its name.</summary>
    /// <typeparam name="T">The type of the element.</typeparam>
    /// <param name="root">The element to search below.</param>
    /// <param name="name">The name in the template.</param>
    /// <returns>The element, or null when no element of the type has the name.</returns>
    internal static T? Find<T>(DependencyObject root, string name)
        where T : FrameworkElement
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            if (child is T match && string.Equals(match.Name, name, StringComparison.Ordinal))
            {
                return match;
            }

            if (Find<T>(child, name) is { } nested)
            {
                return nested;
            }
        }

        return null;
    }

    /// <summary>Waits until a condition is true. It checks the condition once for each frame.</summary>
    /// <param name="condition">The condition.</param>
    /// <returns>True if the condition became true before the timeout.</returns>
    internal static async Task<bool> WaitUntil(Func<bool> condition)
    {
        var start = TimeProvider.System.GetTimestamp();
        while (!condition())
        {
            if (TimeProvider.System.GetElapsedTime(start) > LoadTimeout)
            {
                return false;
            }

            await WaitForFrame();
        }

        return true;
    }

    /// <summary>Closes the open popups of a window, the newest first.</summary>
    /// <param name="root">The root of the window content, or null when it never loaded.</param>
    /// <returns>The completion of the closing.</returns>
    /// <exception cref="InvalidOperationException">A popup stayed open.</exception>
    private static async Task ClosePopups(XamlRoot? root)
    {
        if (root is null)
        {
            return;
        }

        while (VisualTreeHelper.GetOpenPopupsForXamlRoot(root) is { Count: > 0 } popups)
        {
            var count = popups.Count;
            popups[count - 1].IsOpen = false;
            if (!await WaitUntil(() => VisualTreeHelper.GetOpenPopupsForXamlRoot(root).Count < count))
            {
                throw new InvalidOperationException("A popup stayed open after the test.");
            }
        }
    }

    /// <summary>Waits until the current content was drawn, so that errors while drawing belong to the running test.</summary>
    /// <returns>The completion of the frame.</returns>
    private static async Task WaitForFrame()
    {
        // The event comes before a frame is drawn. The second one shows that the first frame is complete.
        var remaining = 2;
        var drawn = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler<object> onRendering = (_, _) =>
        {
            remaining--;
            if (remaining > 0)
            {
                return;
            }

            _ = drawn.TrySetResult();
        };
        CompositionTarget.Rendering += onRendering;
        try
        {
            await drawn.Task.WaitAsync(FrameTimeout);
        }
        finally
        {
            CompositionTarget.Rendering -= onRendering;
        }
    }
}
