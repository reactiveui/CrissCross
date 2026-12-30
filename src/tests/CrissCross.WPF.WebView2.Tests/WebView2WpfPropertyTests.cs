// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using CsCheck;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using TUnit.Core.Executors;
using Color = System.Drawing.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Properties of the browser wrapper.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed class WebView2WpfPropertyTests
{
    /// <summary>The largest zoom difference treated as equal.</summary>
    private const double Tolerance = 0.000001;

    /// <summary>The zoom factor assigned to an unrelated object.</summary>
    private const double UnrelatedZoom = 2.0;

    /// <summary>A zoom factor above the browser's range.</summary>
    private const double ZoomAboveTheRange = 100.0;

    /// <summary>A zoom factor below the browser's range.</summary>
    private const double ZoomBelowTheRange = 0.01;

    /// <summary>Generates opaque colors, the only ones the browser accepts besides fully transparent.</summary>
    private static readonly Gen<Color> Colors = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => Color.FromArgb(r, g, b));

    /// <summary>Generates how many handlers stay subscribed and how many leave.</summary>
    private static readonly Gen<SubscriberCounts> Subscribers = Gen.Select(Gen.Int[1, 3], Gen.Int[0, 3], static (kept, removed) => new SubscriberCounts(kept, removed));

    /// <summary>The calls a caller can make before the browser is ready or after disposal.</summary>
    private enum Command
    {
        /// <summary>Go back.</summary>
        GoBack = 0,

        /// <summary>Go forward.</summary>
        GoForward = 1,

        /// <summary>Reload the page.</summary>
        Reload = 2,

        /// <summary>Stop loading.</summary>
        Stop = 3,

        /// <summary>Navigate to a text.</summary>
        NavigateToString = 4,

        /// <summary>Run a script.</summary>
        ExecuteScript = 5,

        /// <summary>Read the core.</summary>
        Core = 6,

        /// <summary>Dispose both controls.</summary>
        Dispose = 7,

        /// <summary>Ensure the core, after disposal only.</summary>
        Ensure = 8,

        /// <summary>Ensure the core with an environment, after disposal only.</summary>
        EnsureWithEnvironment = 9,
    }

    /// <summary>Verifies each setting is kept by the wrapper, its dependency property and the browser.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_AnyValues_AreForwarded()
    {
        using var wrapper = new WebView2Wpf { AutoDispose = false };
        var browser = Initialize(wrapper);
        var checkedInputs = 0;
        Gen.Select(Colors, Colors, Gen.Double[0.25, 4.0], Gen.Bool, Gen.String.Null(), Drawn.Of).Sample(
            (background, foreground, zoom, drop, folder) =>
            {
                checkedInputs++;
                var properties = new CoreWebView2CreationProperties { UserDataFolder = folder };
                wrapper.DefaultBackgroundColor = background;
                wrapper.DesignModeForegroundColor = foreground;
                wrapper.ZoomFactor = zoom;
                wrapper.AllowExternalDrop = drop;
                wrapper.CreationProperties = properties;
                return wrapper.DefaultBackgroundColor == background
                    && browser.DefaultBackgroundColor == background
                    && Equals(wrapper.GetValue(WebView2Wpf.DefaultBackgroundColorProperty), background)
                    && wrapper.DesignModeForegroundColor == foreground
                    && browser.DesignModeForegroundColor == foreground
                    && Equals(wrapper.GetValue(WebView2Wpf.DesignModeForegroundColorProperty), foreground)
                    && Math.Abs(wrapper.ZoomFactor - zoom) < Tolerance
                    && Math.Abs(browser.ZoomFactor - zoom) < Tolerance
                    && Equals(wrapper.GetValue(WebView2Wpf.ZoomFactorProperty), zoom)
                    && wrapper.AllowExternalDrop == drop
                    && browser.AllowExternalDrop == drop
                    && Equals(wrapper.GetValue(WebView2Wpf.AllowExternalDropProperty), drop)
                    && ReferenceEquals(wrapper.CreationProperties, properties)
                    && ReferenceEquals(browser.CreationProperties, properties)
                    && ReferenceEquals(wrapper.GetValue(WebView2Wpf.CreationPropertiesProperty), properties);
            },
            iter: 50,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the read-only members report whatever the browser holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForwardedMembers_AnyBrowserValues_ReadThrough()
    {
        using var wrapper = new WebView2Wpf { AutoDispose = false };
        var browser = Initialize(wrapper);
        var checkedInputs = 0;
        Gen.Double[0.0, 1.0].Sample(
            opacity =>
            {
                checkedInputs++;
                BrowserTestSupport.Assign(browser, opacity);
                return Math.Abs(wrapper.Opacity - browser.Opacity) < Tolerance
                    && ReferenceEquals(wrapper.OpacityMask, browser.OpacityMask)
                    && ReferenceEquals(wrapper.Effect, browser.Effect)
                    && ReferenceEquals(wrapper.ContextMenu, browser.ContextMenu)
                    && ReferenceEquals(wrapper.FocusVisualStyle, browser.FocusVisualStyle)
                    && ReferenceEquals(wrapper.InputScope, browser.InputScope)
                    && ReferenceEquals(wrapper.CoreWebView2, browser.CoreWebView2)
                    && wrapper.CanGoBack == browser.CanGoBack
                    && wrapper.CanGoForward == browser.CanGoForward;
            },
            iter: 25,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies overlay content and automatic disposal return what was set before initialization.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentAndAutoDispose_AnyValues_RoundTrip()
    {
        using var wrapper = new WebView2Wpf();
        var checkedInputs = 0;
        Gen.Select(Gen.String.Null(), Gen.Bool, Drawn.Of).Sample(
            (content, autoDispose) =>
            {
                checkedInputs++;
                wrapper.Content = content!;
                wrapper.AutoDispose = autoDispose;
                return Equals(wrapper.Content, content)
                    && Equals(wrapper.GetValue(WebView2Wpf.ContentProperty), content)
                    && wrapper.AutoDispose == autoDispose
                    && Equals(wrapper.GetValue(WebView2Wpf.AutoDisposeProperty), autoDispose);
            },
            iter: 100,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the overlay window shows the content, whether or not the parent window had loaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_AnyContentAndParent_ShowsTheContentInTheOverlay()
    {
        var checkedInputs = 0;
        Gen.Select(Gen.String.Null(), Gen.String.Null(), Gen.Bool, Drawn.Of).Sample(
            (first, second, insideWindow) =>
            {
                checkedInputs++;
                var wrapper = new WebView2Wpf { AutoDispose = false, Content = first! };
                var window = new Window();
                if (insideWindow)
                {
                    wrapper.BeginInit();
                    window.Content = wrapper;
                    wrapper.EndInit();
                    window.Show();
                    WpfTestPump.Until(() => HostedOverlay.Find(wrapper) is not null);
                }
                else
                {
                    _ = Initialize(wrapper);
                }

                var overlay = ((WindowHost<Window>)((Grid)((ContentControl)wrapper).Content).Children[1]).Window;
                var shown = Equals(overlay.Content, first);
                wrapper.Content = second!;
                var updated = Equals(overlay.Content, second);
                wrapper.Dispose();
                window.Close();
                return shown && updated && !HostedOverlay.Follows(wrapper, overlay);
            },
            iter: 15,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies every command behaves as the raw browser does, before it is ready and after disposal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Commands_AnySequenceWithoutACore_BehaveAsTheBrowserDoes()
    {
        var checkedInputs = 0;
        Gen.Select(Gen.Enum<Command>().Array[1, 12], Gen.String, Drawn.Of).Sample(
            (commands, text) =>
            {
                checkedInputs++;
                var wrapper = new WebView2Wpf();
                var browser = new WebView2();
                var disposed = false;
                var agrees = true;
                foreach (var command in commands)
                {
                    if (command == Command.Dispose)
                    {
                        wrapper.Dispose();
                        browser.Dispose();
                        disposed = true;
                    }
                    else if (disposed || command < Command.Ensure)
                    {
                        agrees &= Call(wrapper, command, text) == Call(browser, command, text);
                    }
                }

                wrapper.Dispose();
                browser.Dispose();
                return agrees;
            },
            iter: 40,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies scripts return generated values, commands act, and browser changes reach the wrapper.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadyBrowser_AnyValues_RunScriptsAndNavigate()
    {
        var environment = BrowserTestSupport.CreateEnvironment();
        using var wrapper = new WebView2Wpf { AutoDispose = false };
        var window = BrowserTestSupport.Show(wrapper);
        WpfTestPump.Run(() => wrapper.EnsureCoreWebView2Async(environment));
        var browser = Browser(wrapper);
        var checkedInputs = 0;
        Gen.Select(Gen.Int, Gen.String, Gen.Int[0, 1_000_000], Gen.Double[0.5, 2.0], Drawn.Of).Sample(
            (number, text, page, zoom) =>
            {
                checkedInputs++;

                // Two different addresses of real pages: the browser reports no address for a data page.
                var first = new Uri(BrowserTestSupport.PageAddress(browser.CoreWebView2, page));
                var second = new Uri(BrowserTestSupport.PageAddress(browser.CoreWebView2, -page - 1));
                var numberResult = WpfTestPump.Run(() => wrapper.ExecuteScriptAsync($"{number}"));
                var textResult = WpfTestPump.Run(() => wrapper.ExecuteScriptAsync(BrowserTestSupport.Literal(text)));

                BrowserTestSupport.Navigate(browser, () => wrapper.NavigateToString($"<body>{page}</body>"));
                var fromString = Body(wrapper);
                BrowserTestSupport.Navigate(browser, () => wrapper.Source = first);
                var sent = Equals(browser.Source, first);

                // Only the browser is told to move, so the wrapper has to follow it.
                BrowserTestSupport.Navigate(browser, () => browser.CoreWebView2.Navigate(second.AbsoluteUri));
                var followed = Equals(wrapper.Source, second);
                BrowserTestSupport.Navigate(browser, wrapper.GoBack);
                WpfTestPump.Until(() => (bool)wrapper.GetValue(WebView2Wpf.CanGoForwardProperty));
                var back = Body(wrapper);
                var followedBack = Equals(wrapper.Source, first);
                BrowserTestSupport.Navigate(browser, wrapper.GoForward);
                WpfTestPump.Until(() => (bool)wrapper.GetValue(WebView2Wpf.CanGoBackProperty));
                BrowserTestSupport.Navigate(browser, wrapper.Reload);
                wrapper.Stop();
                var forward = Body(wrapper);
                var followedForward = Equals(wrapper.Source, second);
                wrapper.ZoomFactor = zoom;
                var pushed = Math.Abs(browser.ZoomFactor - zoom) < Tolerance;

                // The browser only announces a zoom set in code when it has to clamp it.
                browser.ZoomFactor = ZoomAboveTheRange;
                WpfTestPump.Until(() => wrapper.ZoomFactor > zoom && Math.Abs(wrapper.ZoomFactor - browser.ZoomFactor) < Tolerance);

                return pushed
                    && numberResult == $"{number}"
                    && BrowserTestSupport.Text(textResult) == text
                    && fromString == $"{page}"
                    && sent
                    && followed
                    && followedBack
                    && followedForward
                    && back == first.Query
                    && forward == second.Query
                    && ReferenceEquals(wrapper.CoreWebView2, browser.CoreWebView2)
                    && wrapper.CanGoBack == browser.CanGoBack
                    && wrapper.CanGoForward == browser.CanGoForward
                    && Equals(wrapper.GetValue(WebView2Wpf.SourceProperty), browser.Source);
            },
            iter: 5,
            threads: 1);
        window.Close();

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies every event reaches each subscriber and none that unsubscribed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Events_AnySubscribers_ReachOnlyThoseStillSubscribed()
    {
        var environment = BrowserTestSupport.CreateEnvironment();
        using var wrapper = new WebView2Wpf { AutoDispose = false };
        var window = BrowserTestSupport.Show(wrapper);
        WpfTestPump.Run(() => wrapper.EnsureCoreWebView2Async(environment));
        var browser = Browser(wrapper);
        var page = 0;
        var zoomed = false;
        var checkedInputs = 0;

        void NavigateOn()
        {
            page++;
            var address = BrowserTestSupport.PageAddress(browser.CoreWebView2, page);
            BrowserTestSupport.Navigate(browser, () => browser.CoreWebView2.Navigate(address));
        }

        // A zoom set in code raises the event only when the browser has to clamp it. Alternating ends always changes it.
        void Zoom()
        {
            zoomed = !zoomed;
            wrapper.ZoomFactor = zoomed ? ZoomAboveTheRange : ZoomBelowTheRange;
        }

        Subscribers.Sample(
            counts =>
            {
                var (kept, removed) = counts;
                checkedInputs++;
                return Delivers<CoreWebView2NavigationStartingEventArgs>(h => wrapper.NavigationStarting += h, h => wrapper.NavigationStarting -= h, kept, removed, NavigateOn)
                    && Delivers<CoreWebView2ContentLoadingEventArgs>(h => wrapper.ContentLoading += h, h => wrapper.ContentLoading -= h, kept, removed, NavigateOn)
                    && Delivers<CoreWebView2SourceChangedEventArgs>(h => wrapper.SourceChanged += h, h => wrapper.SourceChanged -= h, kept, removed, NavigateOn)
                    && wrapper.Source.Query == $"?n={page}"
                    && Delivers<CoreWebView2NavigationCompletedEventArgs>(h => wrapper.NavigationCompleted += h, h => wrapper.NavigationCompleted -= h, kept, removed, NavigateOn)
                    && Delivers<CoreWebView2WebMessageReceivedEventArgs>(
                        h => wrapper.WebMessageReceived += h,
                        h => wrapper.WebMessageReceived -= h,
                        kept,
                        removed,
                        () => WpfTestPump.Run(() => wrapper.ExecuteScriptAsync("window.chrome.webview.postMessage(1)")))
                    && Delivers<EventArgs>(
                        h => wrapper.ZoomFactorChanged += h,
                        h => wrapper.ZoomFactorChanged -= h,
                        kept,
                        removed,
                        Zoom);
            },
            iter: 5,
            threads: 1);
        window.Close();

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies each way of ensuring the core produces one and tells only the current subscribers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnsureCoreWebView2Async_AnyOverload_CreatesTheCoreAndRaisesTheEvent()
    {
        var environment = BrowserTestSupport.CreateEnvironment();
        var checkedInputs = 0;
        Gen.Select(Gen.Bool, Gen.Bool, Subscribers, Drawn.Of).Sample(
            (withOptions, supply, subscribers) =>
            {
                checkedInputs++;
                using var wrapper = new WebView2Wpf { AutoDispose = false };
                var window = BrowserTestSupport.Show(wrapper);
                var chosen = supply ? environment : null;
                var options = supply ? environment.CreateCoreWebView2ControllerOptions() : null;
                var delivered = Delivers<CoreWebView2InitializationCompletedEventArgs>(
                    h => wrapper.CoreWebView2InitializationCompleted += h,
                    h => wrapper.CoreWebView2InitializationCompleted -= h,
                    subscribers.Kept,
                    subscribers.Removed,
                    () => WpfTestPump.Run(() => withOptions
                        ? wrapper.EnsureCoreWebView2Async(chosen, options)
                        : wrapper.EnsureCoreWebView2Async(chosen!)));
                var ready = wrapper.CoreWebView2 is not null
                    && (!supply || wrapper.CoreWebView2.Environment.UserDataFolder == environment.UserDataFolder);
                window.Close();
                return delivered && ready;
            },
            iter: 4,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the latest automatic disposal setting decides what the browser unloading does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoDispose_AnySettings_LatestOneDecides()
    {
        var checkedInputs = 0;
        Gen.Select(Gen.Bool.Array[0, 5], Gen.Bool.Array[0, 5], Drawn.Of).Sample(
            (before, after) =>
            {
                checkedInputs++;
                var wrapper = new WebView2Wpf();
                foreach (var setting in before)
                {
                    wrapper.AutoDispose = setting;
                }

                var browser = Initialize(wrapper);
                foreach (var setting in after)
                {
                    wrapper.AutoDispose = setting;
                }

                var expected = wrapper.AutoDispose;
                browser.RaiseEvent(new(FrameworkElement.UnloadedEvent));
                var disposed = HostedOverlay.IsDisposed(wrapper);
                wrapper.Dispose();
                return disposed == expected;
            },
            iter: 25,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies only managed disposal releases the browser and overlay, whatever calls came before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_AnySequence_OnlyAManagedCallReleases()
    {
        var checkedInputs = 0;
        Gen.Bool.Array[1, 5].Sample(
            calls =>
            {
                checkedInputs++;
                var wrapper = new ExposedWebView();
                var browser = Initialize(wrapper);
                var overlay = HostedOverlay.Find(wrapper)!;
                foreach (var managed in calls)
                {
                    if (managed)
                    {
                        wrapper.Dispose();
                    }
                    else
                    {
                        wrapper.DisposeCore(false);
                    }
                }

                var managedCalled = Array.IndexOf(calls, true) >= 0;
                var agrees = HostedOverlay.Follows(wrapper, overlay) != managedCalled
                    && BrowserTestSupport.Outcome(() => _ = browser.CoreWebView2) == (managedCalled ? typeof(ObjectDisposedException) : null);
                wrapper.Dispose();
                return agrees
                    && !HostedOverlay.Follows(wrapper, overlay)
                    && BrowserTestSupport.Outcome(() => _ = browser.CoreWebView2) == typeof(ObjectDisposedException);
            },
            iter: 15,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies every source is forwarded to the browser and a null source leaves it unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Source_AnyAddressThenNull_KeepsTheBrowserSource()
    {
        using var wrapper = new WebView2Wpf { AutoDispose = false };
        var browser = Initialize(wrapper);
        var checkedInputs = 0;
        Gen.Int.Sample(
            page =>
            {
                checkedInputs++;
                var source = new Uri($"data:text/html,{page}");
                wrapper.Source = source;
                var kept = Equals(wrapper.Source, source) && Equals(wrapper.GetValue(WebView2Wpf.SourceProperty), source);
                wrapper.Source = null!;
                return kept && wrapper.Source is null && Equals(browser.Source, source);
            },
            iter: 20,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies setting the wrapper's properties on an unrelated object does not fail.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_SetOnAnotherObject_AreIgnored()
    {
        PropertyAssignment[] assignments =
        [
            new(WebView2Wpf.AutoDisposeProperty, false),
            new(WebView2Wpf.AllowExternalDropProperty, false),
            new(WebView2Wpf.CreationPropertiesProperty, new CoreWebView2CreationProperties()),
            new(WebView2Wpf.ContentProperty, "content"),
            new(WebView2Wpf.DefaultBackgroundColorProperty, Color.Navy),
            new(WebView2Wpf.DesignModeForegroundColorProperty, Color.Navy),
            new(WebView2Wpf.SourceProperty, new Uri("about:blank")),
            new(WebView2Wpf.ZoomFactorProperty, UnrelatedZoom),
        ];
        var checkedInputs = 0;
        Gen.Shuffle(assignments).Sample(
            order =>
            {
                checkedInputs++;
                var other = new DependencyObject();
                return Array.TrueForAll(order, assignment =>
                {
                    other.SetValue(assignment.Property, assignment.Value);
                    return Equals(other.GetValue(assignment.Property), assignment.Value);
                });
            },
            iter: 10,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks that an event calls every handler still subscribed and no removed one.</summary>
    /// <typeparam name="T">The event data type.</typeparam>
    /// <param name="add">Subscribes a handler.</param>
    /// <param name="remove">Unsubscribes a handler.</param>
    /// <param name="kept">How many handlers stay.</param>
    /// <param name="removed">How many handlers leave.</param>
    /// <param name="raise">Causes the event.</param>
    /// <param name="subscription">The text of <paramref name="add"/>, which names the event if it never arrives.</param>
    /// <returns>Whether delivery was right.</returns>
    /// <exception cref="TimeoutException">The event did not arrive.</exception>
    private static bool Delivers<T>(
        Action<EventHandler<T>> add,
        Action<EventHandler<T>> remove,
        int kept,
        int removed,
        Action raise,
        [CallerArgumentExpression(nameof(add))] string? subscription = null)
    {
        var calls = new int[kept + removed];
        var handlers = new EventHandler<T>[calls.Length];
        for (var index = 0; index < handlers.Length; index++)
        {
            var slot = index;
            handlers[index] = (_, _) => calls[slot]++;
            add(handlers[index]);
        }

        for (var index = kept; index < handlers.Length; index++)
        {
            remove(handlers[index]);
        }

        // Added last, so every earlier handler has run by the time it does.
        var raised = false;
        EventHandler<T> last = (_, _) => raised = true;
        add(last);
        raise();
        try
        {
            WpfTestPump.Until(() => raised);
        }
        catch (TimeoutException exception)
        {
            throw new TimeoutException($"No event arrived after {subscription}.", exception);
        }

        remove(last);

        var right = true;
        for (var index = 0; index < handlers.Length; index++)
        {
            right &= index < kept ? calls[index] > 0 : calls[index] == 0;
            remove(handlers[index]);
        }

        return right;
    }

    /// <summary>Initializes the wrapper without showing it, so the browser has no core.</summary>
    /// <param name="wrapper">The wrapper.</param>
    /// <returns>The browser inside the wrapper.</returns>
    private static WebView2 Initialize(WebView2Wpf wrapper)
    {
        wrapper.BeginInit();
        wrapper.EndInit();
        return Browser(wrapper);
    }

    /// <summary>Gets the browser inside an initialized wrapper.</summary>
    /// <param name="wrapper">The wrapper.</param>
    /// <returns>The browser.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static WebView2 Browser(WebView2Wpf wrapper) => (WebView2)((Grid)((ContentControl)wrapper).Content).Children[0];

    /// <summary>Reads the text of the page on screen.</summary>
    /// <param name="wrapper">The wrapper.</param>
    /// <returns>The text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string? Body(WebView2Wpf wrapper) =>
        BrowserTestSupport.Text(WpfTestPump.Run(() => wrapper.ExecuteScriptAsync("document.body.textContent")));

    /// <summary>Makes one call on the wrapper.</summary>
    /// <param name="wrapper">The wrapper.</param>
    /// <param name="command">The call.</param>
    /// <param name="text">A text argument.</param>
    /// <returns>How the call ended.</returns>
    private static Type? Call(WebView2Wpf wrapper, Command command, string text) => command switch
    {
        Command.GoBack => BrowserTestSupport.Outcome(wrapper.GoBack),
        Command.GoForward => BrowserTestSupport.Outcome(wrapper.GoForward),
        Command.Reload => BrowserTestSupport.Outcome(wrapper.Reload),
        Command.Stop => BrowserTestSupport.Outcome(wrapper.Stop),
        Command.NavigateToString => BrowserTestSupport.Outcome(() => wrapper.NavigateToString(text)),
        Command.ExecuteScript => BrowserTestSupport.Outcome(() => (Task)wrapper.ExecuteScriptAsync(text)),
        Command.Core => BrowserTestSupport.Outcome(() => _ = wrapper.CoreWebView2),
        Command.Ensure => BrowserTestSupport.Outcome(() => wrapper.EnsureCoreWebView2Async()),
        _ => BrowserTestSupport.Outcome(() => wrapper.EnsureCoreWebView2Async((CoreWebView2Environment)null!)),
    };

    /// <summary>Makes the same call on the raw browser.</summary>
    /// <param name="browser">The browser.</param>
    /// <param name="command">The call.</param>
    /// <param name="text">A text argument.</param>
    /// <returns>How the call ended.</returns>
    private static Type? Call(WebView2 browser, Command command, string text) => command switch
    {
        Command.GoBack => BrowserTestSupport.Outcome(browser.GoBack),
        Command.GoForward => BrowserTestSupport.Outcome(browser.GoForward),
        Command.Reload => BrowserTestSupport.Outcome(browser.Reload),
        Command.Stop => BrowserTestSupport.Outcome(browser.Stop),
        Command.NavigateToString => BrowserTestSupport.Outcome(() => browser.NavigateToString(text)),
        Command.ExecuteScript => BrowserTestSupport.Outcome(() => (Task)browser.ExecuteScriptAsync(text)),
        Command.Core => BrowserTestSupport.Outcome(() => _ = browser.CoreWebView2),
        Command.Ensure => BrowserTestSupport.Outcome(() => browser.EnsureCoreWebView2Async()),
        _ => BrowserTestSupport.Outcome(() => browser.EnsureCoreWebView2Async((CoreWebView2Environment)null!)),
    };

    /// <summary>Exposes the protected dispose method.</summary>
    private sealed class ExposedWebView : WebView2Wpf
    {
        /// <summary>Runs the protected dispose method.</summary>
        /// <param name="disposing">Whether disposal is explicit.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void DisposeCore(bool disposing) => Dispose(disposing);
    }
}
