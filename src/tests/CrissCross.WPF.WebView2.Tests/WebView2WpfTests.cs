// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Exercises the browser wrapper and its overlay window, without starting the browser runtime.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed class WebView2WpfTests
{
    /// <summary>Verifies initialization without a parent window hosts the browser and the overlay.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_NoParentWindow_HostsBrowserAndOverlay()
    {
        var overlay = new Border();
        using var browser = new WebView2Wpf { Content = overlay };

        Initialize(browser);
        var layout = (Grid)((ContentControl)browser).Content;
        var inner = layout.Children[0];
        var window = ((WindowHost<Window>)layout.Children[1]).Window;
        var hosted = window.Content;
        var replacement = new Border();
        browser.Content = replacement;

        await Assert.That(inner).IsTypeOf<WebView2>();
        await Assert.That(hosted).IsSameReferenceAs(overlay);
        await Assert.That(window.Content).IsSameReferenceAs(replacement);
    }

    /// <summary>Verifies the settings given before initialization are still held after the window has loaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_GivenBeforeInitialization_AreKept()
    {
        const double Zoom = 1.25;
        var overlay = new Border();
        var browser = new WebView2Wpf
        {
            AllowExternalDrop = false,
            AutoDispose = false,
            Content = overlay,
            DefaultBackgroundColor = System.Drawing.Color.Navy,
            DesignModeForegroundColor = System.Drawing.Color.White,
            ZoomFactor = Zoom,
        };
        var window = new Window { Content = browser };

        window.Show();
        WpfTestPump.Drain();
        var drop = browser.AllowExternalDrop;
        var autoDispose = browser.AutoDispose;
        var zoom = browser.ZoomFactor;
        var background = browser.DefaultBackgroundColor;
        var foreground = browser.DesignModeForegroundColor;
        var content = browser.Content;
        browser.Dispose();
        window.Close();

        await Assert.That(drop).IsFalse();
        await Assert.That(autoDispose).IsFalse();
        await Assert.That(zoom).IsEqualTo(Zoom);
        await Assert.That(background).IsEqualTo(System.Drawing.Color.Navy);
        await Assert.That(foreground).IsEqualTo(System.Drawing.Color.White);
        await Assert.That(content).IsSameReferenceAs(overlay);
    }

    /// <summary>Verifies a browser inside a window that has not loaded waits for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_ParentWindowNotLoaded_HostsAfterTheWindowLoads()
    {
        var browser = new WebView2Wpf { AutoDispose = false };
        var window = new Window();
        browser.BeginInit();
        window.Content = browser;
        browser.EndInit();
        var before = HostedOverlay.Find(browser);

        window.Show();
        WpfTestPump.Drain();
        var after = HostedOverlay.Find(browser);
        browser.Dispose();
        window.Close();

        await Assert.That(before).IsNull();
        await Assert.That(after).IsNotNull();
    }

    /// <summary>Verifies a browser disposed while it waits for its window creates no overlay when the window loads.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhileWaitingForTheWindow_CreatesNoOverlay()
    {
        var browser = new WebView2Wpf();
        var window = new Window();
        browser.BeginInit();
        window.Content = browser;
        browser.EndInit();

        browser.Dispose();
        browser.Dispose();
        window.Show();
        WpfTestPump.Drain();
        window.Close();

        await Assert.That(HostedOverlay.IsDisposed(browser)).IsTrue();
        await Assert.That(HostedOverlay.Find(browser)).IsNull();
    }

    /// <summary>Verifies a browser disposed before initialization creates no overlay window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_AfterDispose_CreatesNothing()
    {
        var browser = new WebView2Wpf();
        browser.Dispose();

        Initialize(browser);

        await Assert.That(HostedOverlay.Find(browser)).IsNull();
    }

    /// <summary>Verifies disposal without managed cleanup releases nothing, and a later disposal releases the overlay.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WithoutThenWithDisposing_ReleasesOnTheSecondCall()
    {
        var browser = new ExposedWebView();
        Initialize(browser);
        var overlay = HostedOverlay.Find(browser)!;

        browser.DisposeCore(false);
        var keptOverlay = HostedOverlay.Follows(browser, overlay);
        var disposedByFinalizer = HostedOverlay.IsDisposed(browser);
        browser.Dispose();

        await Assert.That(keptOverlay).IsTrue();
        await Assert.That(disposedByFinalizer).IsFalse();
        await Assert.That(HostedOverlay.Follows(browser, overlay)).IsFalse();
        await Assert.That(HostedOverlay.IsDisposed(browser)).IsTrue();
    }

    /// <summary>Verifies the browser unloading disposes the wrapper only when automatic disposal is on.</summary>
    /// <param name="before">The setting before initialization.</param>
    /// <param name="after">The setting after initialization.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, true)]
    [Arguments(true, false)]
    [Arguments(false, true)]
    [Arguments(false, false)]
    public async Task AutoDispose_BrowserUnloads_FollowsTheLatestSetting(bool before, bool after)
    {
        var browser = new WebView2Wpf { AutoDispose = before };
        Initialize(browser);
        browser.AutoDispose = after;
        var inner = (WebView2)((Grid)((ContentControl)browser).Content).Children[0];

        inner.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        var disposed = HostedOverlay.IsDisposed(browser);
        browser.Dispose();

        await Assert.That(disposed).IsEqualTo(after);
    }

    /// <summary>Verifies the pre-initialization browser surface.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BrowserMembers_BeforeTheCoreExists_ReportAnIdleBrowser()
    {
        using var browser = new WebView2Wpf();

        browser.GoBack();
        browser.GoForward();
        var canGoBack = browser.CanGoBack;
        var canGoForward = browser.CanGoForward;
        var opacity = browser.Opacity;
        object?[] unset = [browser.OpacityMask, browser.Effect, browser.ContextMenu, browser.InputScope, browser.CoreWebView2];
        _ = browser.FocusVisualStyle;
        browser.Source = null!;
        browser.CreationProperties = null!;

        await Assert.That(canGoBack).IsFalse();
        await Assert.That(canGoForward).IsFalse();
        await Assert.That(opacity).IsEqualTo(1.0);
        await Assert.That(unset).ContainsOnly(static value => value is null);
        await Assert.That(browser.Reload).Throws<InvalidOperationException>();
        await Assert.That(browser.Stop).Throws<InvalidOperationException>();
        await Assert.That(() => browser.NavigateToString("<p/>")).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies the asynchronous members are refused by a disposed browser.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AsynchronousMembers_AfterDispose_AreRefused()
    {
        var browser = new WebView2Wpf();
        browser.Dispose();

        await Assert.That(await Fails(() => browser.ExecuteScriptAsync("1"))).IsTrue();
        await Assert.That(await Fails(() => browser.EnsureCoreWebView2Async((CoreWebView2Environment)null!))).IsTrue();
        await Assert.That(await Fails(() => browser.EnsureCoreWebView2Async())).IsTrue();
    }

    /// <summary>Verifies every event accepts and removes a handler.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Events_AddAndRemove_DoNotRaise()
    {
        using var browser = new WebView2Wpf();
        var raised = 0;
        EventHandler<CoreWebView2ContentLoadingEventArgs> contentLoading = (_, _) => raised++;
        EventHandler<CoreWebView2InitializationCompletedEventArgs> initialized = (_, _) => raised++;
        EventHandler<CoreWebView2NavigationCompletedEventArgs> completed = (_, _) => raised++;
        EventHandler<CoreWebView2NavigationStartingEventArgs> starting = (_, _) => raised++;
        EventHandler<CoreWebView2SourceChangedEventArgs> sourceChanged = (_, _) => raised++;
        EventHandler<CoreWebView2WebMessageReceivedEventArgs> message = (_, _) => raised++;
        EventHandler<EventArgs> zoomChanged = (_, _) => raised++;

        browser.ContentLoading += contentLoading;
        browser.CoreWebView2InitializationCompleted += initialized;
        browser.NavigationCompleted += completed;
        browser.NavigationStarting += starting;
        browser.SourceChanged += sourceChanged;
        browser.WebMessageReceived += message;
        browser.ZoomFactorChanged += zoomChanged;
        browser.ContentLoading -= contentLoading;
        browser.CoreWebView2InitializationCompleted -= initialized;
        browser.NavigationCompleted -= completed;
        browser.NavigationStarting -= starting;
        browser.SourceChanged -= sourceChanged;
        browser.WebMessageReceived -= message;
        browser.ZoomFactorChanged -= zoomChanged;

        await Assert.That(raised).IsEqualTo(0);
    }

    /// <summary>Verifies removing the creation settings leaves the browser with the last ones it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreationProperties_SetToNull_KeepsTheBrowserSettings()
    {
        using var browser = new WebView2Wpf { AutoDispose = false };
        Initialize(browser);
        var inner = (WebView2)((Grid)((ContentControl)browser).Content).Children[0];
        var properties = new CoreWebView2CreationProperties();

        browser.CreationProperties = properties;
        browser.CreationProperties = null!;

        await Assert.That(browser.CreationProperties).IsNull();
        await Assert.That(inner.CreationProperties).IsSameReferenceAs(properties);
    }

    /// <summary>Verifies a browser whose core cannot be created reports the failure and follows no history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoreInitialization_Fails_LeavesTheHistoryCommandsOff()
    {
        var missingRuntime = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        using var browser = new WebView2Wpf { AutoDispose = false, CreationProperties = new() { BrowserExecutableFolder = missingRuntime } };
        var window = BrowserTestSupport.Show(browser);
        bool? succeeded = null;
        browser.CoreWebView2InitializationCompleted += (_, e) => succeeded = e.IsSuccess;
        var failed = false;

        try
        {
            WpfTestPump.Run(() => browser.EnsureCoreWebView2Async());
        }
        catch (Exception)
        {
            failed = true;
        }

        var canGoBack = (bool)browser.GetValue(WebView2Wpf.CanGoBackProperty);
        window.Close();

        await Assert.That(failed).IsTrue();
        await Assert.That(succeeded).IsFalse();
        await Assert.That(canGoBack).IsFalse();
    }

    /// <summary>Raises the initialized notification.</summary>
    /// <param name="browser">The wrapper.</param>
    private static void Initialize(FrameworkElement browser)
    {
        browser.BeginInit();
        browser.EndInit();
    }

    /// <summary>Reports whether an operation fails because the browser cannot be used.</summary>
    /// <param name="operation">The operation.</param>
    /// <returns>Whether it threw.</returns>
    private static async Task<bool> Fails(Func<Task> operation)
    {
        try
        {
            await operation();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }

    /// <summary>Exposes the protected dispose method.</summary>
    private sealed class ExposedWebView : WebView2Wpf
    {
        /// <summary>Runs the protected dispose method.</summary>
        /// <param name="disposing">Whether disposal is explicit.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void DisposeCore(bool disposing) => Dispose(disposing);
    }
}
