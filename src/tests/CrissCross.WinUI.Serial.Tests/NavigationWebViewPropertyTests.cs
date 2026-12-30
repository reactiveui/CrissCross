// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using Windows.UI;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Property checks for <see cref="NavigationWebView"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed class NavigationWebViewPropertyTests
{
    /// <summary>The number of initialization overloads.</summary>
    private const int OverloadCount = 3;

    /// <summary>The browser commands a sequence draws from.</summary>
    private static readonly Action<NavigationWebView>[] Commands =
    [
        static browser => browser.GoBack(),
        static browser => browser.GoForward(),
        static browser => browser.Reload(),
        static browser => browser.Stop(),
        static browser => browser.NavigateToString("<p>page</p>"),
    ];

    /// <summary>Checks the overlay settings reach the routed host.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task OverlaySettings_ReachTheFrame() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.String, Gen.OneOf((bool?)null, true, false), Gen.Bool, Gen.String[Gen.Char.AlphaNumeric, 0, 8], Drawn.Of),
            static input =>
                {
                    var (content, enabled, autoDispose, hostName) = input;
                    using var browser = new NavigationWebView { Content = content, NavigateBackIsEnabled = enabled, AutoDispose = autoDispose, HostName = hostName };
                    return Equals(browser.Content, content)
                        && Equals(browser.NavigationFrame.Content, content)
                        && Equals(browser.GetValue(NavigationWebView.ContentProperty), content)
                        && browser.NavigateBackIsEnabled == enabled
                        && browser.NavigationFrame.NavigateBackIsEnabled == enabled
                        && (bool?)browser.GetValue(NavigationWebView.NavigateBackIsEnabledProperty) == enabled
                        && browser.AutoDispose == autoDispose
                        && (bool)browser.GetValue(NavigationWebView.AutoDisposeProperty) == autoDispose
                        && browser.HostName == hostName
                        && (string)browser.GetValue(NavigationWebView.HostNameProperty) == hostName;
                },
            iterations: 15)).IsTrue();

    /// <summary>Checks the browser settings reach the browser. WebView2 accepts only opaque or clear backgrounds.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task BrowserSettings_ReachTheBrowser() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.Int[0, 1000], Gen.Bool, Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of),
            static input =>
                {
                    var (page, opaque, red, green, blue) = input;
                    var address = new Uri($"about:blank#{page}");
                    var color = Color.FromArgb(opaque ? byte.MaxValue : byte.MinValue, red, green, blue);
                    using var browser = new NavigationWebView { Source = address, DefaultBackgroundColor = color };
                    return browser.Source == address
                        && browser.WebBrowser.Source == address
                        && (Uri)browser.GetValue(NavigationWebView.SourceProperty) == address
                        && browser.DefaultBackgroundColor == color
                        && browser.WebBrowser.DefaultBackgroundColor == color
                        && (Color)browser.GetValue(NavigationWebView.DefaultBackgroundColorProperty) == color;
                },
            iterations: 10)).IsTrue();

    /// <summary>Checks a loaded control is registered under its latest route name only.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task HostName_RenamesWhileLoaded_LeaveOnlyTheCurrentRoute() =>
        Gen.OneOf(Gen.Const(string.Empty), Gen.String[Gen.Char['a', 'c'], 1, 2]).Array[1, 5]
            .SampleAsync(
                static names => WinUiThread.Holds(async () =>
                {
                    var prefix = TestHosts.UniqueName();
                    using var browser = new NavigationWebView { AutoDispose = false };
                    var window = await NativeWait.Load(browser);
                    try
                    {
                        var fallback = browser.NavigationFrame.Name;
                        var previous = fallback;
                        foreach (var name in names)
                        {
                            browser.HostName = name.Length == 0 ? name : prefix + name;
                            var route = name.Length == 0 ? fallback : prefix + name;
                            var isValid = browser.NavigationFrame.HostName == route
                                && HostRegistration.IsRegistered(route)
                                && (previous == route || previous == fallback || !HostRegistration.IsRegistered(previous));
                            if (!isValid)
                            {
                                return false;
                            }

                            previous = route;
                        }

                        return true;
                    }
                    finally
                    {
                        window.Close();
                    }
                }),
                iter: 5,
                threads: 1);

    /// <summary>Checks scripts return their value from the current document.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ExecuteScriptAsync_ReturnsTheValue() =>
        Gen.Select(Gen.Int[-1000, 1000], Gen.Int[-1000, 1000], Drawn.Of).Array[1, 5]
            .SampleAsync(
                static sums => WinUiThread.Holds(async () =>
                {
                    using var browser = new NavigationWebView { AutoDispose = false };
                    var window = await NativeWait.Load(browser);
                    try
                    {
                        await BrowserPages.Start(browser);
                        foreach (var (left, right) in sums)
                        {
                            var result = await browser.ExecuteScriptAsync($"({left}) + ({right})").WaitAsync(NativeWait.Timeout);
                            if (result != (left + right).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    finally
                    {
                        window.Close();
                    }
                }),
                iter: 3,
                threads: 1);

    /// <summary>Checks browser commands are safe in any order on an initialized core.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task BrowserCommands_AnyOrder_KeepTheCore() =>
        Gen.Int[0, Commands.Length - 1].Array[1, 10]
            .SampleAsync(
                static commands => WinUiThread.Holds(async () =>
                {
                    using var browser = new NavigationWebView { AutoDispose = false };
                    var window = await NativeWait.Load(browser);
                    try
                    {
                        await BrowserPages.Start(browser);
                        foreach (var command in commands)
                        {
                            Commands[command](browser);
                        }

                        return browser.CoreWebView2 is not null;
                    }
                    finally
                    {
                        window.Close();
                    }
                }),
                iter: 3,
                threads: 1);

    /// <summary>Checks the address, and the back and forward state, against a list model of the browser history.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CanGoBackAndCanGoForward_MatchAListModel() =>
        Gen.Select(Gen.Enum<BrowserStep>(), Gen.Int[0, BrowserPages.OtherPageCount - 1], static (step, page) => new BrowserMove(step, page)).Array[1, 8]
            .SampleAsync(
                static steps => WinUiThread.Holds(async () =>
                {
                    using var browser = new NavigationWebView { AutoDispose = false };
                    var window = await NativeWait.Load(browser);
                    try
                    {
                        await BrowserPages.Attach(browser);
                        return await BrowserHistoryModel.Matches(browser, steps);
                    }
                    finally
                    {
                        window.Close();
                    }
                }),
                iter: 5,
                threads: 1);

    /// <summary>Checks a page's own navigation is followed, so the earlier address can be set again.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Source_SetAgainAfterPageNavigation_Navigates() =>
        Gen.Select(Gen.Int[0, BrowserPages.Count - 1], Gen.Int[1, BrowserPages.Count - 1], Drawn.Of)
            .SampleAsync(
                static pages => WinUiThread.Holds(async () =>
                {
                    var (first, offset) = pages;
                    var start = BrowserPages.Address(first);
                    var other = BrowserPages.Address((first + offset) % BrowserPages.Count);
                    using var browser = new NavigationWebView { AutoDispose = false };
                    var window = await NativeWait.Load(browser);
                    try
                    {
                        await BrowserPages.Attach(browser);
                        await BrowserPages.Navigate(browser, () => browser.Source = start);
                        await BrowserPages.Navigate(browser, () => _ = browser.ExecuteScriptAsync($"location.href='{other.AbsoluteUri}'"));
                        await NativeWait.Until(() => browser.Source == other);

                        await BrowserPages.Navigate(browser, () => browser.Source = start);

                        return browser.CoreWebView2!.Source == start.AbsoluteUri;
                    }
                    finally
                    {
                        window.Close();
                    }
                }),
                iter: 3,
                threads: 1);

    /// <summary>Checks the core is absent until the first initialization, then stays the same through any overload.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EnsureCoreWebView2Async_AnyMixOfOverloads_KeepsOneCore() =>
        Gen.Int[0, OverloadCount - 1].Array[1, 4]
            .SampleAsync(
                static overloads => WinUiThread.Holds(async () =>
                {
                    var environment = await NativeWait.CreateEnvironment();
                    using var browser = new NavigationWebView { AutoDispose = false };
                    var window = await NativeWait.Load(browser);
                    try
                    {
                        if (browser.CoreWebView2 is not null)
                        {
                            return false;
                        }

                        CoreWebView2? core = null;
                        foreach (var overload in overloads)
                        {
                            try
                            {
                                await BrowserPages.Start(
                                    browser,
                                    () => overload switch
                                    {
                                        0 => browser.EnsureCoreWebView2Async(),
                                        1 => browser.EnsureCoreWebView2Async(environment),
                                        _ => browser.EnsureCoreWebView2Async(environment, environment.CreateCoreWebView2ControllerOptions()),
                                    });
                            }
                            catch (ArgumentException) when (core is not null && overload > 0)
                            {
                                // The browser refuses settings that differ from those its core was created with.
                            }

                            core ??= browser.CoreWebView2;
                            if (core is null || !ReferenceEquals(browser.CoreWebView2, core))
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    finally
                    {
                        window.Close();
                    }
                }),
                iter: 6,
                threads: 1);

    /// <summary>Checks a supplied document is the one shown.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NavigateToString_ShowsTheDocument() =>
        Gen.String[Gen.Char.AlphaNumeric, 1, 20].Array[1, 4]
            .SampleAsync(
                static texts => WinUiThread.Holds(async () =>
                {
                    using var browser = new NavigationWebView { AutoDispose = false };
                    var window = await NativeWait.Load(browser);
                    try
                    {
                        await BrowserPages.Start(browser);
                        foreach (var text in texts)
                        {
                            await BrowserPages.Navigate(browser, () => browser.NavigateToString($"<html><body>{text}</body></html>"));
                            var shown = await browser.ExecuteScriptAsync("document.body.textContent").WaitAsync(NativeWait.Timeout);
                            if (shown != $"\"{text}\"")
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    finally
                    {
                        window.Close();
                    }
                }),
                iter: 3,
                threads: 1);

    /// <summary>Checks back availability follows the routed history.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task CanNavigateBack_FollowsTheRoutedHistory() =>
        await Assert.That(await UiProperty.Holds(
            HostHistoryModel.Steps(),
            static steps =>
                {
                    using var browser = new NavigationWebView { HostName = TestHosts.UniqueName() };
                    browser.SetMainNavigationHost(browser.NavigationFrame);
                    return HostHistoryModel.Matches(browser.NavigationFrame, browser.CanNavigateBack, steps);
                },
            iterations: 30)).IsTrue();

    /// <summary>Checks an element is under itself and every element above it, never under one below it or no root.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task IsUnder_FollowsTheVisualTreeUpwards() =>
        Gen.Select(Gen.Int[0, 5], Gen.Int[0, 5], Drawn.Of)
            .SampleAsync(
                static input => WinUiThread.Holds(async () =>
                {
                    var (first, second) = input;
                    var chain = new Grid[Math.Max(first, second) + 1];
                    for (var i = 0; i < chain.Length; i++)
                    {
                        chain[i] = new();
                        if (i > 0)
                        {
                            chain[i - 1].Children.Add(chain[i]);
                        }
                    }

                    // WinUI links an element to its visual parent only in a tree that is on screen.
                    var window = await NativeWait.Load(chain[0]);
                    try
                    {
                        return NavigationWebView.IsUnder(chain[first], chain[second]) == (second <= first)
                            && !NavigationWebView.IsUnder(chain[first], null)
                            && !NavigationWebView.IsUnder(chain[first], new Grid());
                    }
                    finally
                    {
                        window.Close();
                    }
                }),
                iter: 20,
                threads: 1);

    /// <summary>Checks unloading ends the control exactly when automatic disposal is on.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Unload_DisposesOnlyWithAutoDispose() =>
        Gen.Bool
            .SampleAsync(
                static autoDispose => WinUiThread.Holds(async () =>
                {
                    using var browser = new NavigationWebView { HostName = TestHosts.UniqueName(), AutoDispose = autoDispose };
                    var window = await NativeWait.Load(browser);
                    try
                    {
                        await NativeWait.Unload(window, browser);
                        return browser.NavigationFrame.RequiresSetup != autoDispose
                            && !HostRegistration.IsRegistered(browser.HostName!);
                    }
                    finally
                    {
                        window.Close();
                    }
                }),
                iter: 4,
                threads: 1);

    /// <summary>Checks that once disposed, any number of times, the control releases its route for good.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Dispose_AnyNumberOfTimes_ReleasesTheRoute() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Int[1, 4],
            static count =>
                {
                    var browser = new NavigationWebView { HostName = TestHosts.UniqueName() };
                    browser.SetMainNavigationHost(browser.NavigationFrame);
                    for (var i = 0; i < count; i++)
                    {
                        browser.Dispose();
                    }

                    return !HostRegistration.IsRegistered(browser.HostName!) && !browser.NavigationFrame.RequiresSetup;
                },
            iterations: 10)).IsTrue();

    /// <summary>Checks only a disposing release ends the control.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Dispose_OnlyADisposingReleaseEndsTheControl() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Bool.Array[0, 4],
            static releases =>
                {
                    using var browser = new ReleasingWebView();
                    var ended = false;
                    foreach (var disposing in releases)
                    {
                        browser.Release(disposing);
                        ended |= disposing;
                        if (browser.NavigationFrame.RequiresSetup == ended)
                        {
                            return false;
                        }
                    }

                    return true;
                },
            iterations: 10)).IsTrue();
}
