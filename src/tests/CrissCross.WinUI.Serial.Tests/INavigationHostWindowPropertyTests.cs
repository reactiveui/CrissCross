// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Property checks for <see cref="INavigationHostWindow"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed class INavigationHostWindowPropertyTests
{
    /// <summary>A window seen through the contract holds the values set on it and names the frame it shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NameAndHostNameAndNavigateBackIsEnabledAndNavigationFrame_AreTheWindows() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.OneOf((bool?)null, true, false), Gen.String[Gen.Char.AlphaNumeric, 1, 8], Drawn.Of),
            static input =>
                {
                    var (enabled, suffix) = input;
                    using var window = new NavigationWindow();
                    INavigationHostWindow host = window;
                    var hostName = TestHosts.UniqueName() + suffix;
                    host.HostName = hostName;
                    host.NavigateBackIsEnabled = enabled;
                    bool? published = null;
                    using var subscription = host.CanNavigateBack.Subscribe(value => published = value);

                    return host.HostName == hostName
                        && window.HostName == hostName
                        && host.NavigateBackIsEnabled == enabled
                        && window.NavigationFrame.NavigateBackIsEnabled == enabled
                        && ReferenceEquals(host.NavigationFrame, window.NavigationFrame)
                        && host.Name == ((ISetNavigation)window).Name
                        && published != true;
                },
            iterations: 10)).IsTrue();

    /// <summary>A window can be activated through the contract any number of times.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Activate_AnyNumberOfTimes_KeepsTheHost() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Int[1, 3],
            static count =>
                {
                    using var window = new NavigationWindow();
                    INavigationHostWindow host = window;
                    var frame = host.NavigationFrame;
                    for (var i = 0; i < count; i++)
                    {
                        host.Activate();
                    }

                    window.Close();
                    return ReferenceEquals(host.NavigationFrame, frame);
                },
            iterations: 3)).IsTrue();
}
