// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.Web.WebView2.Core;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Checks <see cref="NavigationWebView"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed partial class NavigationWebViewTests
{
    /// <summary>Checks the state of a new control, including the browser calls that need no core.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Construction_LayersTheOverlayOverTheBrowser()
    {
        using var browser = new NavigationWebView();
        var layout = (Grid)((ContentControl)browser).Content;

        browser.Stop();

        await Assert.That(layout.Children[0]).IsSameReferenceAs(browser.WebBrowser);
        await Assert.That(layout.Children[1]).IsSameReferenceAs(browser.NavigationFrame);
        await Assert.That(browser.AutoDispose).IsTrue();
        await Assert.That(browser.NavigateBackIsEnabled).IsTrue();
        await Assert.That(browser.CoreWebView2).IsNull();
        await Assert.That(browser.CanGoBack).IsFalse();
        await Assert.That(browser.CanGoForward).IsFalse();
        await Assert.That(browser.CanNavigateBack).IsSameReferenceAs(browser.NavigationFrame.CanNavigateBackObservable);
    }

    /// <summary>Checks the control answers to its route name before it loads.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Name_BeforeLoad_IsTheRouteName()
    {
        using var browser = new NavigationWebView();
        await Assert.That(((IUseNavigation)browser).Name).IsEqualTo(browser.NavigationFrame.Name);

        browser.Name = "control";
        await Assert.That(((ISetNavigation)browser).Name).IsEqualTo("control");

        browser.HostName = "host";
        await Assert.That(((IUseHostedNavigation)browser).Name).IsEqualTo("host");
        await Assert.That(browser.NavigationFrame.HostName).IsEqualTo(string.Empty);
    }

    /// <summary>Checks overlay transitions follow the control.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ContentTransitions_ReachTheFrame()
    {
        using var browser = new NavigationWebView();
        var transitions = new TransitionCollection { new EntranceThemeTransition() };

        browser.ContentTransitions = transitions;

        await Assert.That(browser.NavigationFrame.NavigationTransitions).IsSameReferenceAs(transitions);
    }

    /// <summary>Checks unloading disposes the control when automatic disposal is on.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Unload_AutoDispose_DisposesTheControl()
    {
        using var browser = new NavigationWebView { Name = TestHosts.UniqueName() };
        var window = await NativeWait.Load(browser);
        try
        {
            await Assert.That(HostRegistration.IsRegistered(browser.Name)).IsTrue();

            await NativeWait.Unload(window, browser);

            await Assert.That(HostRegistration.IsRegistered(browser.Name)).IsFalse();
            await Assert.That(browser.NavigationFrame.RequiresSetup).IsFalse();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks unloading only unregisters the overlay when automatic disposal is off.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Unload_WithoutAutoDispose_OnlyUnregisters()
    {
        using var browser = new NavigationWebView { HostName = TestHosts.UniqueName(), AutoDispose = false };
        var window = await NativeWait.Load(browser);
        try
        {
            await NativeWait.Unload(window, browser);

            await Assert.That(HostRegistration.IsRegistered(browser.HostName!)).IsFalse();
            await Assert.That(browser.NavigationFrame.RequiresSetup).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a rename after disposal registers nothing.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhileLoaded_StopsRegistration()
    {
        var browser = new NavigationWebView { HostName = TestHosts.UniqueName() };
        var window = await NativeWait.Load(browser);
        try
        {
            browser.Dispose();
            browser.Dispose();
            browser.HostName = TestHosts.UniqueName();

            await Assert.That(HostRegistration.IsRegistered(browser.HostName)).IsFalse();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks disposal without managed resources leaves the control usable.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Dispose_NotDisposing_KeepsTheControl()
    {
        using var browser = new ReleasingWebView();

        browser.Release(false);

        await Assert.That(browser.NavigationFrame.RequiresSetup).IsTrue();
    }

    /// <summary>Checks the browser commands run against an initialized core.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Browser_RunsCommands()
    {
        using var browser = new NavigationWebView { AutoDispose = false };
        var window = await NativeWait.Load(browser);
        try
        {
            await BrowserPages.Start(browser);
            var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            browser.WebBrowser.NavigationCompleted += (sender, args) => completed.TrySetResult();

            browser.NavigateToString("<html><body><p id='text'>shown</p></body></html>");
            await completed.Task.WaitAsync(NativeWait.Timeout);
            var text = await browser.ExecuteScriptAsync("document.getElementById('text').textContent").WaitAsync(NativeWait.Timeout);
            browser.Reload();
            browser.Stop();
            browser.GoBack();
            browser.GoForward();

            await Assert.That(text).IsEqualTo("\"shown\"");
            await Assert.That(browser.CoreWebView2).IsNotNull();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks the core can be initialized with a supplied environment.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task EnsureCoreWebView2Async_WithEnvironment_Initializes()
    {
        using var first = new NavigationWebView { AutoDispose = false };
        using var second = new NavigationWebView { AutoDispose = false };
        var layout = new StackPanel();
        layout.Children.Add(first);
        layout.Children.Add(second);
        var window = await NativeWait.Load(layout);
        try
        {
            var environment = await NativeWait.CreateEnvironment();

            await BrowserPages.Start(first, () => first.EnsureCoreWebView2Async(environment));
            await BrowserPages.Start(second, () => second.EnsureCoreWebView2Async(environment, environment.CreateCoreWebView2ControllerOptions()));

            await Assert.That(first.CoreWebView2).IsNotNull();
            await Assert.That(second.CoreWebView2).IsNotNull();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks the address follows the inner browser, without needing a navigation.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Source_FollowsTheInnerBrowser()
    {
        using var browser = new NavigationWebView { Source = new("about:blank#first") };

        browser.WebBrowser.Source = new("about:blank#second");

        await Assert.That(browser.Source!.AbsoluteUri).IsEqualTo("about:blank#second");
    }
}
