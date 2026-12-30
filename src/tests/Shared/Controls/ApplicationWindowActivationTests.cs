// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationWindowActivation</c>.</summary>
public sealed class ApplicationWindowActivationTests
{
    /// <summary>Open windows that include one of the host's type.</summary>
    private static readonly object[] WithWindow = [1, "window"];

    /// <summary>Open windows without one of the host's type.</summary>
    private static readonly object[] WithoutWindow = [1];

    /// <summary>A window of the host's type means there is nothing to open, and the services are not asked.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ResolveMissingWindow_SkipsTheLookupWhenTheWindowExists()
    {
        var services = new Services(new Navigation("main"));

        var found = ApplicationWindowActivation.ResolveMissingWindow<string, Navigation>(WithWindow, services);

        await Assert.That(found).IsNull();
        await Assert.That(services.Lookups).IsEqualTo(0);
    }

    /// <summary>Without a window of the type, the registered navigation window is returned.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ResolveMissingWindow_ReturnsTheRegisteredWindow()
    {
        var navigation = new Navigation("main");

        var found = ApplicationWindowActivation.ResolveMissingWindow<string, Navigation>(WithoutWindow, new Services(navigation));

        await Assert.That(found).IsSameReferenceAs(navigation);
    }

    /// <summary>Without a window and without a registration, the host cannot start.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ResolveMissingWindow_NeedsARegistration() =>
        await Assert.That(static () => ApplicationWindowActivation.ResolveMissingWindow<string, Navigation>(Array.Empty<object>(), new Services(null)))
            .Throws<InvalidOperationException>();

    /// <summary>Provides the navigation window and counts the requests.</summary>
    /// <param name="navigation">The registered window, or null for none.</param>
    private sealed class Services(Navigation? navigation) : IServiceProvider
    {
        /// <summary>Gets the number of requests.</summary>
        internal int Lookups { get; private set; }

        /// <inheritdoc />
        public object? GetService(Type serviceType)
        {
            Lookups++;
            return navigation;
        }
    }

    /// <summary>A navigation window.</summary>
    /// <param name="Name">The name of the window.</param>
    private sealed record Navigation(string Name);
}
