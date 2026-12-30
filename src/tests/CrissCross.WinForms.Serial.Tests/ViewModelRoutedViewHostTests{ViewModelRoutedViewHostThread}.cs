// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Tests <see cref="ViewModelRoutedViewHost"/>.</summary>
public sealed partial class ViewModelRoutedViewHostTests
{
    /// <summary>Verifies a refresh asked for on another thread runs on the host's own thread.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>A back navigation refreshes every registered host, including those on other UI threads.</remarks>
    [Test]
    public async Task Refresh_FromAnotherThread_ShowsTheViewOnTheHostThread()
    {
        using var host = Register();
        _ = host.Handle;
        var view = Show(host);
        var shownOn = 0;
        host.ControlAdded += (_, _) => shownOn = Environment.CurrentManagedThreadId;

        var refresh = Task.Run(((IViewModelRoutedViewHost)host).Refresh);
        StaThread.PumpUntil(() => refresh.IsCompleted && shownOn != 0);

        var state = new ThreadRefresh(refresh.IsCompletedSuccessfully, shownOn == Environment.CurrentManagedThreadId, ReferenceEquals(host.Content, view));

        await Assert.That(state.IsCompletedSuccessfully).IsTrue();
        await Assert.That(state.OnHostThread).IsTrue();
        await Assert.That(state.Restored).IsTrue();
    }

    /// <summary>Verifies a host that has no window handle yet, and so no thread, refreshes where it is asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_BeforeTheHandleExists_ShowsTheView()
    {
        using var host = Register();
        var view = Show(host);

        var refresh = Task.Run(((IViewModelRoutedViewHost)host).Refresh);
        StaThread.PumpUntil(() => refresh.IsCompleted);

        var restored = refresh.IsCompletedSuccessfully && !host.IsHandleCreated && ReferenceEquals(host.Content, view);

        await Assert.That(restored).IsTrue();
    }

    /// <summary>Verifies a disposed host ignores a refresh from any thread.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_AfterDisposal_DoesNothing()
    {
        var host = Register();
        _ = host.Handle;
        _ = Show(host);
        host.Dispose();

        ((IViewModelRoutedViewHost)host).Refresh();
        var refresh = Task.Run(((IViewModelRoutedViewHost)host).Refresh);
        StaThread.PumpUntil(() => refresh.IsCompleted);

        var ignored = refresh.IsCompletedSuccessfully && host.Content is null;

        await Assert.That(ignored).IsTrue();
    }

    /// <summary>Verifies looking up an unknown host from another thread finds nothing, whatever thread hosts live on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostLookup_UnknownNameFromAnotherThread_FindsNothing()
    {
        using var host = Register();
        _ = host.Handle;

        var lookup = Task.Run(static () => new Route("NoSuchHost").NavigateBack("NoSuchHost"));
        StaThread.PumpUntil(() => lookup.IsCompleted);

        var missing = lookup.Exception?.InnerException is KeyNotFoundException;

        await Assert.That(missing).IsTrue();
    }

    /// <summary>Creates a host registered under its own name.</summary>
    /// <returns>The host.</returns>
    private static ViewModelRoutedViewHost Register()
    {
        var name = $"Threaded{Guid.NewGuid():N}";
        var host = new ViewModelRoutedViewHost { HostName = name };
        new Route(name).SetMainNavigationHost(host);
        return host;
    }

    /// <summary>Navigates to a view and then removes it, leaving a refresh something to restore.</summary>
    /// <param name="host">The host.</param>
    /// <returns>The view.</returns>
    private static TestView<FirstViewModel> Show(ViewModelRoutedViewHost host)
    {
        var view = new TestView<FirstViewModel>();
        host.Navigate(new(new FirstViewModel(), view, null, null, NavigationType.New));
        host.Content = null;
        return view;
    }
}
