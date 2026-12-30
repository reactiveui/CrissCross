// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Wpf;
using TUnit.Core.Executors;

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

/// <summary>Exercises the browser control with a routed overlay, without starting the browser runtime.</summary>
[TestExecutor<WpfNavigationTestExecutor>]
public sealed class NavigationWebViewTests
{
    /// <summary>The name given to the control.</summary>
    private const string ControlName = "WebNavigation";

    /// <summary>Verifies initialization puts the browser and the overlay host in the control's visual tree.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_NamedControl_ShowsBrowserAndOverlayHost()
    {
        using var view = new NavigationWebView { Name = ControlName };
        var nameBefore = ((IUseNavigation)view).Name;
        var frameBefore = view.NavigationFrame;
        var hostedNameBefore = ((IUseHostedNavigation)view).Name;

        Initialize(view);
        var layout = (Grid)((ContentControl)view).Content;
        var browser = layout.Children[0];
        var host = layout.Children[1];
        var hostName = view.NavigationFrame.HostName;
        var useName = ((IUseNavigation)view).Name;
        var hostedName = ((IUseHostedNavigation)view).Name;
        var canNavigateBack = view.CanNavigateBack;
        var overlay = view.Content;

        await Assert.That(nameBefore).IsEqualTo(ControlName);
        await Assert.That(hostedNameBefore).IsEqualTo(ControlName);
        await Assert.That(frameBefore).IsNull();
        await Assert.That(browser).IsTypeOf<WebView2>();
        await Assert.That(host).IsTypeOf<WindowHost<NavigationWindow>>();
        await Assert.That(hostName).IsEqualTo(ControlName);
        await Assert.That(useName).IsEqualTo(ControlName);
        await Assert.That(hostedName).IsEqualTo(ControlName);
        await Assert.That(canNavigateBack).IsNotNull();
        await Assert.That(overlay).IsNull();
    }

    /// <summary>Verifies the control carries on while the hosted window's template has no frame, and takes one that arrives later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindFrame_HostInALaterTemplate_TakesItAndShowsTheContent()
    {
        var overlay = new Border();
        using var view = new NavigationWebView { Content = overlay };
        var window = new NavigationWindow { Name = "FramelessWebWindow", Template = new(typeof(NavigationWindow)) { VisualTree = new(typeof(Grid)) } };

        NavigationWebView.BindFrame(view, window);
        var before = view.NavigationFrame;
        view.Content = overlay;
        window.Template = new(typeof(NavigationWindow)) { VisualTree = new(typeof(ViewModelRoutedViewHost), "NavigationFrame") };
        _ = window.ApplyTemplate();
        var after = view.NavigationFrame;
        var expected = window.NavigationFrame;
        var shown = after?.Content;
        window.Close();

        await Assert.That(before).IsNull();
        await Assert.That(after).IsNotNull();
        await Assert.That(after).IsSameReferenceAs(expected);
        await Assert.That(shown).IsSameReferenceAs(overlay);
    }

    /// <summary>Verifies overlay content set before and after initialization reaches the routed frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Content_BeforeAndAfterInitialization_IsShownInTheFrame()
    {
        var first = new Border();
        var second = new Border();
        using var view = new NavigationWebView { Content = first };

        Initialize(view);
        var shownFirst = view.NavigationFrame.Content;
        view.Content = second;
        var shownSecond = view.NavigationFrame.Content;

        await Assert.That(shownFirst).IsSameReferenceAs(first);
        await Assert.That(shownSecond).IsSameReferenceAs(second);
    }

    /// <summary>Verifies navigation settings reach the hosted window before and after initialization.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationSettings_BeforeAndAfterInitialization_ReachTheHostedWindow()
    {
        using var view = new NavigationWebView { NavigateBackIsEnabled = false, Transition = TransitionType.Move };

        Initialize(view);
        var window = HostedWindow(view);
        var enabledBefore = window.NavigateBackIsEnabled;
        var transitionBefore = window.Transition;
        view.NavigateBackIsEnabled = true;
        view.Transition = TransitionType.Fade;

        await Assert.That(enabledBefore).IsFalse();
        await Assert.That(transitionBefore).IsEqualTo(TransitionType.Move);
        await Assert.That(window.NavigateBackIsEnabled).IsTrue();
        await Assert.That(window.Transition).IsEqualTo(TransitionType.Fade);
    }

    /// <summary>Verifies the pre-initialization browser surface.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BrowserMembers_BeforeTheCoreExists_ReportAnIdleBrowser()
    {
        using var view = new NavigationWebView();

        view.GoBack();
        view.GoForward();
        var canGoBack = view.CanGoBack;
        var canGoForward = view.CanGoForward;
        var opacity = view.Opacity;
        object?[] unset = [view.OpacityMask, view.Effect, view.ContextMenu, view.InputScope];
        _ = view.FocusVisualStyle;
        view.Source = null!;

        await Assert.That(canGoBack).IsFalse();
        await Assert.That(canGoForward).IsFalse();
        await Assert.That(opacity).IsEqualTo(1.0);
        await Assert.That(unset).ContainsOnly(static value => value is null);
        await Assert.That(view.Reload).Throws<InvalidOperationException>();
        await Assert.That(view.Stop).Throws<InvalidOperationException>();
        await Assert.That(() => view.NavigateToString("<p/>")).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies the asynchronous members are refused by a disposed browser.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AsynchronousMembers_AfterDispose_AreRefused()
    {
        var view = new NavigationWebView();
        view.Dispose();

        await Assert.That(await Fails(() => view.ExecuteScriptAsync("1"))).IsTrue();
        await Assert.That(await Fails(() => view.EnsureCoreWebView2Async())).IsTrue();
        await Assert.That(await Fails(() => view.EnsureCoreWebView2Async(null, null))).IsTrue();
        await Assert.That(await Fails(() => view.EnsureCoreWebView2Async(null!))).IsTrue();
    }

    /// <summary>Verifies the browser unloading disposes the control only when automatic disposal is on.</summary>
    /// <param name="settings">The automatic disposal values assigned before initialization.</param>
    /// <param name="after">The value assigned after initialization.</param>
    /// <param name="expected">The expected number of disposals.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(new bool[0], true, 1)]
    [Arguments(new bool[0], false, 0)]
    [Arguments(new[] { false, true }, false, 0)]
    [Arguments(new[] { false }, true, 1)]
    public async Task AutoDispose_BrowserUnloads_FollowsTheLatestSetting(bool[] settings, bool after, int expected)
    {
        var view = new CountingWebView();
        foreach (var setting in settings)
        {
            view.AutoDispose = setting;
        }

        Initialize(view);
        view.AutoDispose = after;
        var browser = (WebView2)((Grid)((ContentControl)view).Content).Children[0];
        browser.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        var disposals = view.Disposals;
        view.Dispose();

        await Assert.That(disposals).IsEqualTo(expected);
    }

    /// <summary>Verifies a control disposed before initialization creates no overlay window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_AfterDispose_CreatesNothing()
    {
        var view = new NavigationWebView();
        view.Dispose();

        Initialize(view);

        await Assert.That(view.NavigationFrame).IsNull();
        await Assert.That(((ContentControl)view).Content).IsNull();
    }

    /// <summary>Verifies disposal without managed cleanup releases nothing, and later disposals release once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WithoutThenWithDisposing_ReleasesOnce()
    {
        var view = new CountingWebView();
        Initialize(view);
        var window = HostedWindow(view);
        var closed = 0;
        window.Closed += (_, _) => closed++;

        view.DisposeCore(false);
        var closedByFinalizer = closed;
        view.Dispose();
        view.Dispose();

        await Assert.That(closedByFinalizer).IsEqualTo(0);
        await Assert.That(closed).IsEqualTo(1);
    }

    /// <summary>Raises the initialized notification.</summary>
    /// <param name="view">The control.</param>
    private static void Initialize(FrameworkElement view)
    {
        view.BeginInit();
        view.EndInit();
    }

    /// <summary>Gets the window hosted over the browser.</summary>
    /// <param name="view">An initialized control.</param>
    /// <returns>The hosted window.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static NavigationWindow HostedWindow(NavigationWebView view) =>
        ((WindowHost<NavigationWindow>)((Grid)((ContentControl)view).Content).Children[1]).Window;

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
