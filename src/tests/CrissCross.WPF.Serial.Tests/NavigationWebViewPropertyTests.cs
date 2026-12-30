// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using CsCheck;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using ReactiveUI.Binding;
using TUnit.Core.Executors;
using Color = System.Drawing.Color;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Properties of the browser control with a routed overlay.</summary>
[TestExecutor<WpfNavigationTestExecutor>]
public sealed class NavigationWebViewPropertyTests
{
    /// <summary>The largest zoom difference treated as equal.</summary>
    private const double Tolerance = 0.000001;

    /// <summary>The zoom factor assigned to an unrelated object.</summary>
    private const double UnrelatedZoom = 2.0;

    /// <summary>A zoom factor above the browser's range.</summary>
    private const double ZoomAboveTheRange = 100.0;

    /// <summary>Generates opaque colors, the only ones the browser accepts besides fully transparent.</summary>
    private static readonly Gen<Color> Colors = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => Color.FromArgb(r, g, b));

    /// <summary>Generates element names, including none.</summary>
    private static readonly Gen<string> Names = Gen.OneOf(Gen.Const(string.Empty), Gen.String[Gen.Char['a', 'z'], 1, 8]);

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

        /// <summary>Dispose both controls.</summary>
        Dispose = 6,

        /// <summary>Ensure the core, after disposal only.</summary>
        Ensure = 7,

        /// <summary>Ensure the core with options, after disposal only.</summary>
        EnsureWithOptions = 8,

        /// <summary>Ensure the core with an environment, after disposal only.</summary>
        EnsureWithEnvironment = 9,
    }

    /// <summary>Verifies each browser setting is kept by the control, its dependency property and the browser.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BrowserSettings_AnyValues_AreForwarded()
    {
        using var view = new NavigationWebView { AutoDispose = false };
        var browser = Initialize(view);
        var checkedInputs = 0;
        Gen.Select(Colors, Colors, Gen.Double[0.25, 4.0], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            (background, foreground, zoom, drop, autoDispose) =>
            {
                checkedInputs++;
                view.DefaultBackgroundColor = background;
                view.DesignModeForegroundColor = foreground;
                view.ZoomFactor = zoom;
                view.AllowExternalDrop = drop;
                view.AutoDispose = autoDispose;
                return view.DefaultBackgroundColor == background
                    && browser.DefaultBackgroundColor == background
                    && Equals(view.GetValue(NavigationWebView.DefaultBackgroundColorProperty), background)
                    && view.DesignModeForegroundColor == foreground
                    && browser.DesignModeForegroundColor == foreground
                    && Equals(view.GetValue(NavigationWebView.DesignModeForegroundColorProperty), foreground)
                    && Math.Abs(view.ZoomFactor - zoom) < Tolerance
                    && Math.Abs(browser.ZoomFactor - zoom) < Tolerance
                    && Equals(view.GetValue(NavigationWebView.ZoomFactorProperty), zoom)
                    && view.AllowExternalDrop == drop
                    && browser.AllowExternalDrop == drop
                    && Equals(view.GetValue(NavigationWebView.AllowExternalDropProperty), drop)
                    && view.AutoDispose == autoDispose
                    && Equals(view.GetValue(NavigationWebView.AutoDisposeProperty), autoDispose);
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
        using var view = new NavigationWebView { AutoDispose = false };
        var browser = Initialize(view);
        var checkedInputs = 0;
        Gen.Double[0.0, 1.0].Sample(
            opacity =>
            {
                checkedInputs++;
                BrowserTestSupport.Assign(browser, opacity);
                return Math.Abs(view.Opacity - browser.Opacity) < Tolerance
                    && ReferenceEquals(view.OpacityMask, browser.OpacityMask)
                    && ReferenceEquals(view.Effect, browser.Effect)
                    && ReferenceEquals(view.ContextMenu, browser.ContextMenu)
                    && ReferenceEquals(view.FocusVisualStyle, browser.FocusVisualStyle)
                    && ReferenceEquals(view.InputScope, browser.InputScope)
                    && view.CanGoBack == browser.CanGoBack
                    && view.CanGoForward == browser.CanGoForward;
            },
            iter: 25,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the navigation settings and content return what was set before initialization.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationSettings_AnyValues_RoundTrip()
    {
        using var view = new NavigationWebView();
        var checkedInputs = 0;
        Gen.Select(Gen.OneOf<bool?>(null, false, true), Gen.Enum<TransitionType>(), Gen.String, Drawn.Of).Sample(
            (enabled, transition, content) =>
            {
                checkedInputs++;
                view.NavigateBackIsEnabled = enabled;
                view.Transition = transition;
                view.Content = content;
                return view.NavigateBackIsEnabled == enabled
                    && Equals(view.GetValue(NavigationWebView.NavigateBackIsEnabledProperty), enabled)
                    && view.Transition == transition
                    && Equals(view.GetValue(NavigationWebView.TransitionProperty), transition)
                    && Equals(view.Content, content)
                    && Equals(view.GetValue(NavigationWebView.ContentProperty), content)
                    && view.NavigationFrame is null;
            },
            iter: 100,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies initialization builds a routed frame carrying the name, settings and content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_AnyNameAndSettings_ConfiguresTheFrame()
    {
        var checkedInputs = 0;
        Gen.Select(Names, Gen.OneOf<bool?>(null, false, true), Gen.Enum<TransitionType>(), Gen.String.Null(), Drawn.Of).Sample(
            (name, enabled, transition, content) =>
            {
                checkedInputs++;
                using var view = new NavigationWebView { Name = name, NavigateBackIsEnabled = enabled, Transition = transition, Content = content! };
                _ = Initialize(view);
                var frame = view.NavigationFrame;
                return frame.NavigateBackIsEnabled == enabled
                    && frame.Transition == transition
                    && Equals(frame.Content, content)
                    && ReferenceEquals(view.GetValue(NavigationWebView.NavigationFrameProperty), frame)
                    && (name.Length == 0 ? frame.HostName.Length > 0 : frame.HostName == name)
                    && ((IUseNavigation)view).Name == frame.HostName
                    && ((IUseHostedNavigation)view).Name == frame.HostName;
            },
            iter: 20,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the back stream announces what a plain history predicts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanNavigateBack_AnySequence_MatchesASimpleHistory()
    {
        var checkedInputs = 0;
        Gen.Bool.Array[1, 12].Sample(
            forwards =>
            {
                checkedInputs++;
                using var view = new NavigationWebView { Name = $"web{Guid.NewGuid():N}" };
                _ = Initialize(view);
                view.NavigationFrame.ViewLocator = new TestViewLocator();
                var model = new HostHistoryModel();
                var announced = new List<bool?>();
                using var subscription = view.CanNavigateBack.Subscribe(announced.Add);
                foreach (var forward in forwards)
                {
                    if (forward)
                    {
                        var next = new TestViewModel();
                        view.NavigationFrame.Navigate(new NavigationResolution(next, new TestView(), null, null, NavigationType.New));
                        model.Forward(next, reset: false);
                    }
                    else
                    {
                        _ = view.NavigationFrame.NavigateBack();
                        _ = model.Back();
                    }
                }

                return announced.SequenceEqual(model.BackStates);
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
                var view = new NavigationWebView();
                var browser = new WebView2();
                var disposed = false;
                var agrees = true;
                foreach (var command in commands)
                {
                    if (command == Command.Dispose)
                    {
                        view.Dispose();
                        browser.Dispose();
                        disposed = true;
                    }
                    else if (disposed || command < Command.Ensure)
                    {
                        agrees &= Call(view, command, text) == Call(browser, command, text);
                    }
                }

                view.Dispose();
                browser.Dispose();
                return agrees;
            },
            iter: 40,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies scripts return generated values and browser commands act on a ready browser.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadyBrowser_AnyValues_RunScriptsAndNavigate()
    {
        var environment = BrowserTestSupport.CreateEnvironment();
        using var view = new NavigationWebView { AutoDispose = false };
        var window = BrowserTestSupport.Show(view);
        WpfTestPump.Run(() => view.EnsureCoreWebView2Async(environment));
        var browser = Browser(view);
        var checkedInputs = 0;
        Gen.Select(Gen.Int, Gen.String, Gen.Int[0, 1_000_000], Gen.Double[0.5, 2.0], Drawn.Of).Sample(
            (number, text, page, zoom) =>
            {
                checkedInputs++;

                // Two different addresses of real pages: the browser reports no address for a data page.
                var first = new Uri(BrowserTestSupport.PageAddress(browser.CoreWebView2, page));
                var second = new Uri(BrowserTestSupport.PageAddress(browser.CoreWebView2, -page - 1));
                var numberResult = WpfTestPump.Run(() => view.ExecuteScriptAsync($"{number}"));
                var textResult = WpfTestPump.Run(() => view.ExecuteScriptAsync(BrowserTestSupport.Literal(text)));

                BrowserTestSupport.Navigate(browser, () => view.NavigateToString($"<body>{page}</body>"));
                var fromString = Body(view);
                BrowserTestSupport.Navigate(browser, () => view.Source = first);
                var sent = Equals(browser.Source, first);

                // Only the browser is told to move, so the view has to follow it.
                BrowserTestSupport.Navigate(browser, () => browser.CoreWebView2.Navigate(second.AbsoluteUri));
                var followed = Equals(view.Source, second);
                BrowserTestSupport.Navigate(browser, view.GoBack);
                WpfTestPump.Until(() => view.CanGoForward);
                var back = Body(view);
                var followedBack = Equals(view.Source, first);
                BrowserTestSupport.Navigate(browser, view.GoForward);
                WpfTestPump.Until(() => view.CanGoBack);
                BrowserTestSupport.Navigate(browser, view.Reload);
                view.Stop();
                var forward = Body(view);
                var followedForward = Equals(view.Source, second);
                view.ZoomFactor = zoom;
                var pushed = Math.Abs(browser.ZoomFactor - zoom) < Tolerance;

                // The browser only announces a zoom set in code when it has to clamp it.
                browser.ZoomFactor = ZoomAboveTheRange;
                WpfTestPump.Until(() => view.ZoomFactor > zoom && Math.Abs(view.ZoomFactor - browser.ZoomFactor) < Tolerance);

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
                    && view.CanGoBack == browser.CanGoBack
                    && view.CanGoForward == browser.CanGoForward;
            },
            iter: 5,
            threads: 1);
        window.Close();

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies each way of ensuring the core produces one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnsureCoreWebView2Async_AnyOverload_CreatesTheCore()
    {
        var environment = BrowserTestSupport.CreateEnvironment();
        var checkedInputs = 0;
        Gen.Select(Gen.Int[0, 2], Gen.Bool, Drawn.Of).Sample(
            (overload, supply) =>
            {
                checkedInputs++;
                using var view = new NavigationWebView { AutoDispose = false };
                var window = BrowserTestSupport.Show(view);
                var chosen = supply ? environment : null;
                var options = supply ? environment.CreateCoreWebView2ControllerOptions() : null;
                WpfTestPump.Run(() => overload switch
                {
                    0 => view.EnsureCoreWebView2Async(),
                    1 => view.EnsureCoreWebView2Async(chosen, options),
                    _ => view.EnsureCoreWebView2Async(chosen!),
                });
                var core = Browser(view).CoreWebView2;
                var ready = core is not null
                    && (!supply || overload == 0 || core.Environment.UserDataFolder == environment.UserDataFolder);
                window.Close();
                return ready;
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
                var view = new CountingWebView();
                foreach (var setting in before)
                {
                    view.AutoDispose = setting;
                }

                var browser = Initialize(view);
                foreach (var setting in after)
                {
                    view.AutoDispose = setting;
                }

                var expected = view.AutoDispose ? 1 : 0;
                browser.RaiseEvent(new(FrameworkElement.UnloadedEvent));
                var disposals = view.Disposals;
                view.Dispose();
                return disposals == expected;
            },
            iter: 25,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies only managed disposal releases the browser and window, whatever calls came before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_AnySequence_OnlyAManagedCallReleases()
    {
        var checkedInputs = 0;
        Gen.Bool.Array[1, 5].Sample(
            calls =>
            {
                checkedInputs++;
                var view = new CountingWebView();
                var browser = Initialize(view);
                var window = ((WindowHost<NavigationWindow>)((Grid)((ContentControl)view).Content).Children[1]).Window;
                var closed = 0;
                window.Closed += (_, _) => closed++;
                foreach (var managed in calls)
                {
                    if (managed)
                    {
                        view.Dispose();
                    }
                    else
                    {
                        view.DisposeCore(false);
                    }
                }

                var managedCalled = Array.IndexOf(calls, true) >= 0;
                var agrees = closed == (managedCalled ? 1 : 0)
                    && BrowserTestSupport.Outcome(() => _ = browser.CoreWebView2) == (managedCalled ? typeof(ObjectDisposedException) : null);
                view.Dispose();
                agrees &= closed == 1 && BrowserTestSupport.Outcome(() => _ = browser.CoreWebView2) == typeof(ObjectDisposedException);
                window.Close();
                return agrees;
            },
            iter: 15,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies setting the control's properties on an unrelated object changes nothing and does not fail.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_SetOnAnotherObject_AreIgnored()
    {
        PropertyAssignment[] assignments =
        [
            new(NavigationWebView.AutoDisposeProperty, false),
            new(NavigationWebView.NavigateBackIsEnabledProperty, false),
            new(NavigationWebView.TransitionProperty, TransitionType.Move),
            new(NavigationWebView.SourceProperty, new Uri("about:blank")),
            new(NavigationWebView.ZoomFactorProperty, UnrelatedZoom),
            new(NavigationWebView.ContentProperty, "content"),
            new(NavigationWebView.DefaultBackgroundColorProperty, Color.Navy),
            new(NavigationWebView.AllowExternalDropProperty, false),
            new(NavigationWebView.DesignModeForegroundColorProperty, Color.Navy),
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

    /// <summary>Verifies every source is forwarded to the browser and a null source leaves it unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Source_AnyAddressThenNull_KeepsTheBrowserSource()
    {
        using var view = new NavigationWebView { AutoDispose = false };
        var browser = Initialize(view);
        var checkedInputs = 0;
        Gen.Int.Sample(
            page =>
            {
                checkedInputs++;
                var source = new Uri($"data:text/html,{page}");
                view.Source = source;
                var kept = Equals(view.Source, source) && Equals(view.GetValue(NavigationWebView.SourceProperty), source);
                view.Source = null!;
                return kept && view.Source is null && Equals(browser.Source, source);
            },
            iter: 20,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Supplies a missing argument explicitly, so that the longer overload is called.</summary>
    /// <typeparam name="T">The argument type.</typeparam>
    /// <returns>Null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Absent<T>()
        where T : class => null!;

    /// <summary>Initializes the control without showing it, so the browser has no core.</summary>
    /// <param name="view">The control.</param>
    /// <returns>The browser inside the control.</returns>
    private static WebView2 Initialize(NavigationWebView view)
    {
        view.BeginInit();
        view.EndInit();
        return Browser(view);
    }

    /// <summary>Gets the browser inside an initialized control.</summary>
    /// <param name="view">The control.</param>
    /// <returns>The browser.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static WebView2 Browser(NavigationWebView view) => (WebView2)((Grid)((ContentControl)view).Content).Children[0];

    /// <summary>Reads the text of the page on screen.</summary>
    /// <param name="view">The control.</param>
    /// <returns>The text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string? Body(NavigationWebView view) =>
        BrowserTestSupport.Text(WpfTestPump.Run(() => view.ExecuteScriptAsync("document.body.textContent")));

    /// <summary>Makes one call on the wrapper.</summary>
    /// <param name="view">The wrapper.</param>
    /// <param name="command">The call.</param>
    /// <param name="text">A text argument.</param>
    /// <returns>How the call ended.</returns>
    private static Type? Call(NavigationWebView view, Command command, string text) => command switch
    {
        Command.GoBack => BrowserTestSupport.Outcome(view.GoBack),
        Command.GoForward => BrowserTestSupport.Outcome(view.GoForward),
        Command.Reload => BrowserTestSupport.Outcome(view.Reload),
        Command.Stop => BrowserTestSupport.Outcome(view.Stop),
        Command.NavigateToString => BrowserTestSupport.Outcome(() => view.NavigateToString(text)),
        Command.ExecuteScript => BrowserTestSupport.Outcome(() => (Task)view.ExecuteScriptAsync(text)),
        Command.Ensure => BrowserTestSupport.Outcome(() => view.EnsureCoreWebView2Async()),
        Command.EnsureWithOptions => BrowserTestSupport.Outcome(() => view.EnsureCoreWebView2Async(Absent<CoreWebView2Environment>(), Absent<CoreWebView2ControllerOptions>())),
        _ => BrowserTestSupport.Outcome(() => view.EnsureCoreWebView2Async((CoreWebView2Environment)null!)),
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
        Command.Ensure => BrowserTestSupport.Outcome(() => browser.EnsureCoreWebView2Async()),
        Command.EnsureWithOptions => BrowserTestSupport.Outcome(() => browser.EnsureCoreWebView2Async(Absent<CoreWebView2Environment>(), Absent<CoreWebView2ControllerOptions>())),
        _ => BrowserTestSupport.Outcome(() => browser.EnsureCoreWebView2Async((CoreWebView2Environment)null!)),
    };

    /// <summary>Counts explicit disposals.</summary>
    private sealed class CountingWebView : NavigationWebView
    {
        /// <summary>Gets the number of explicit disposals.</summary>
        public int Disposals { get; private set; }

        /// <summary>Runs the protected dispose method.</summary>
        /// <param name="disposing">Whether disposal is explicit.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void DisposeCore(bool disposing) => Dispose(disposing);

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Disposals++;
            }

            base.Dispose(disposing);
        }
    }
}
