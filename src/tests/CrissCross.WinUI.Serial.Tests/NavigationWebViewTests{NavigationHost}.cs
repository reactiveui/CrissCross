// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Tests <see cref="NavigationWebView"/>.</summary>
public sealed partial class NavigationWebViewTests
{
    /// <summary>The bounded wait for native visual-tree loading.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromMinutes(2);

    /// <summary>Checks a loaded browser registers the routed overlay contained in its visual tree.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task WebView_LoadedOverlayRoutesAndRenames()
    {
        using var browser = new NavigationWebView { HostName = Guid.NewGuid().ToString() };
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        browser.Loaded += (sender, args) => loaded.TrySetResult();
        var window = new Window { Content = browser };
        try
        {
            window.Activate();
            window.AppWindow.Hide();
            await loaded.Task.WaitAsync(LoadTimeout);
            var visualRoot = (Grid)((ContentControl)browser).Content;
            await Assert.That(visualRoot.Children).Contains(browser.WebBrowser);
            await Assert.That(visualRoot.Children).Contains(browser.NavigationFrame);
            using var first = new TestViewModel();
            using var second = new TestViewModel();
            browser.NavigationFrame.Navigate(TestHosts.Resolve(first, new()));
            browser.NavigationFrame.Navigate(TestHosts.Resolve(second, new()));
            var oldName = browser.HostName;
            browser.HostName = Guid.NewGuid().ToString();
            var caller = new HostRegistration(browser.HostName);
            await Assert.That(() => caller.NavigateBack(oldName)).Throws<KeyNotFoundException>();
            await Assert.That(caller.NavigateBack(browser.HostName)).IsSameReferenceAs(first);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a browser that moves to another place in its window is not disposed.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task WebView_MovedInItsWindowKeepsItsRoute()
    {
        var routeName = Guid.NewGuid().ToString();
        using var browser = new NavigationWebView { HostName = routeName, AutoDispose = true };
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var unloaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        browser.Loaded += (_, _) => _ = loaded.TrySetResult();
        browser.Unloaded += (_, _) => _ = unloaded.TrySetResult();
        var panel = new Grid { Children = { browser } };
        var window = new Window { Content = panel };
        try
        {
            window.Activate();
            window.AppWindow.Hide();
            await loaded.Task.WaitAsync(LoadTimeout);
            using var first = new TestViewModel();
            using var second = new TestViewModel();
            browser.NavigationFrame.Navigate(TestHosts.Resolve(first, new()));
            browser.NavigationFrame.Navigate(TestHosts.Resolve(second, new()));

            // WinUI can raise the two events of a move in either order.
            var loadedAgain = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            browser.Loaded += (_, _) => _ = loadedAgain.TrySetResult();
            _ = panel.Children.Remove(browser);
            panel.Children.Add(browser);
            panel.UpdateLayout();
            await Task.WhenAll(loadedAgain.Task, unloaded.Task).WaitAsync(LoadTimeout);
            await WaitForQueue(panel);
            await Assert.That(new HostRegistration(routeName).NavigateBack(routeName)).IsSameReferenceAs(first);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a browser is disposed when it leaves the window together with its parent.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task WebView_RemovedWithItsParentIsDisposed()
    {
        var routeName = Guid.NewGuid().ToString();
        using var browser = new NavigationWebView { HostName = routeName, AutoDispose = true };
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var unloaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        browser.Loaded += (_, _) => _ = loaded.TrySetResult();
        browser.Unloaded += (_, _) => _ = unloaded.TrySetResult();
        var parent = new Grid { Children = { browser } };
        var panel = new Grid { Children = { parent } };
        var window = new Window { Content = panel };
        try
        {
            window.Activate();
            window.AppWindow.Hide();
            await loaded.Task.WaitAsync(LoadTimeout);
            using var model = new TestViewModel();
            browser.NavigationFrame.Navigate(TestHosts.Resolve(model, new()));
            _ = panel.Children.Remove(parent);
            await unloaded.Task.WaitAsync(LoadTimeout);
            await WaitForQueue(panel);
            await Assert.That(browser.NavigationFrame.Content).IsNull();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a browser is disposed, and its route released, when a plain window that holds it closes.</summary>
    /// <param name="nested">Whether the browser is inside a panel, rather than the window's whole content.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task WebView_ClosedWithItsWindowIsDisposed(bool nested)
    {
        var routeName = Guid.NewGuid().ToString();
        using var browser = new NavigationWebView { HostName = routeName, AutoDispose = true };
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        browser.Loaded += (_, _) => _ = loaded.TrySetResult();
        var window = new Window { Content = nested ? new Grid { Children = { browser } } : browser };
        window.Activate();
        window.AppWindow.Hide();
        await loaded.Task.WaitAsync(LoadTimeout);
        using var model = new TestViewModel();
        browser.NavigationFrame.Navigate(TestHosts.Resolve(model, new()));

        window.Close();

        await NativeWait.Until(() => !browser.NavigationFrame.RequiresSetup);
        await Assert.That(HostRegistration.IsRegistered(routeName)).IsFalse();
    }

    /// <summary>Checks a browser that moves to a second window keeps its route, and is disposed when that window closes.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task WebView_MovedToAnotherWindowKeepsItsRoute()
    {
        var routeName = Guid.NewGuid().ToString();
        using var browser = new NavigationWebView { HostName = routeName, AutoDispose = true };
        var source = new Grid { Children = { browser } };
        var target = new Grid();
        var first = await NativeWait.Load(source);
        var second = await NativeWait.Load(target);
        try
        {
            using var earlier = new TestViewModel();
            using var later = new TestViewModel();
            browser.NavigationFrame.Navigate(TestHosts.Resolve(earlier, new()));
            browser.NavigationFrame.Navigate(TestHosts.Resolve(later, new()));
            var loadedAgain = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            browser.Loaded += (_, _) => _ = loadedAgain.TrySetResult();

            _ = source.Children.Remove(browser);
            target.Children.Add(browser);
            target.UpdateLayout();
            await loadedAgain.Task.WaitAsync(LoadTimeout);
            await WaitForQueue(target);

            await Assert.That(new HostRegistration(routeName).NavigateBack(routeName)).IsSameReferenceAs(earlier);

            second.Close();
            await NativeWait.Until(() => !browser.NavigationFrame.RequiresSetup);
            await Assert.That(HostRegistration.IsRegistered(routeName)).IsFalse();
        }
        finally
        {
            first.Close();
        }
    }

    /// <summary>Checks a browser that is in the window but not loaded yet is kept, and one that is in no window is disposed.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task WebView_WaitingToLoadIsKept()
    {
        var routeName = Guid.NewGuid().ToString();
        using var browser = new NavigationWebView { HostName = routeName, AutoDispose = true };
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        browser.Loaded += (_, _) => _ = loaded.TrySetResult();
        var panel = new Grid();
        var window = await NativeWait.Load(panel);
        try
        {
            panel.Children.Add(browser);

            // Loaded has not been raised yet, which is the state a browser can be in between two places.
            await Assert.That(browser.IsLoaded).IsFalse();
            NavigationWebView.DisposeIfRemoved(browser);
            await Assert.That(browser.NavigationFrame.RequiresSetup).IsTrue();
            NavigationWebView.ReleaseAfterUnload(browser);
            await WaitForQueue(panel);
            await Assert.That(browser.NavigationFrame.RequiresSetup).IsTrue();

            await loaded.Task.WaitAsync(LoadTimeout);
            NavigationWebView.DisposeIfRemoved(browser);
            NavigationWebView.ReleaseAfterUnload(browser);
            await Assert.That(HostRegistration.IsRegistered(routeName)).IsTrue();
        }
        finally
        {
            window.Close();
        }

        using var detached = new NavigationWebView { AutoDispose = true };
        NavigationWebView.DisposeIfRemoved(detached);
        await Assert.That(detached.NavigationFrame.RequiresSetup).IsFalse();
    }

    /// <summary>Waits until the application thread has done all the work that is in its queue now.</summary>
    /// <param name="element">An element of the thread.</param>
    /// <returns>The completion of the work.</returns>
    /// <exception cref="InvalidOperationException">The queue has shut down.</exception>
    private static Task WaitForQueue(FrameworkElement element)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        return element.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, done.SetResult)
            ? done.Task.WaitAsync(LoadTimeout)
            : throw new InvalidOperationException("The queue has shut down.");
    }
}
