// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Example tests for <see cref="ViewModelRoutedViewHost"/>.</summary>
public sealed partial class ViewModelRoutedViewHostTests
{
    /// <summary>Verifies the host takes its initial locator from the service locator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_UsesTheRegisteredLocator()
    {
        using var host = new ViewModelRoutedViewHost();

        var state = new HostDefaults(
            host.ViewLocator,
            AppLocator.Current.GetService<IViewLocator>(),
            host.HostName,
            host.NavigateBackIsEnabled,
            host.CanNavigateBack);

        await Assert.That(state.ViewLocator).IsSameReferenceAs(state.Registered);
        await Assert.That(state.HostName).IsEqualTo(string.Empty);
        await Assert.That(state.NavigateBackIsEnabled).IsNull();
        await Assert.That(state.CanNavigateBack).IsNull();
    }
}
