// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>BBCodeNavigationFailedEventArgs</c>.</summary>
public sealed class BBCodeNavigationFailedEventArgsPropertyTests
{
    /// <summary>The arguments cannot be made without their address or their error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_WithoutAnAddressOrError_Throws()
    {
        await Assert.That(static () => new BBCodeNavigationFailedEventArgs(null!, new InvalidOperationException())).Throws<ArgumentNullException>();
        await Assert.That(static () => new BBCodeNavigationFailedEventArgs(new("http://host"), null!)).Throws<ArgumentNullException>();
    }

    /// <summary>A missing exception is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_WithoutAnException_Throws() =>
        await Assert.That(static () => new BBCodeNavigationFailedEventArgs(new("https://example.test/"), null!)).Throws<ArgumentNullException>();
}
