// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>BBCodeNavigationFailedEventArgs</c>.</summary>
public sealed class BBCodeNavigationFailedEventArgsTests
{
    /// <summary>The event data reports what it was made with.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task EventDataAndRegistrations_ReportTheirParts()
    {
        var uri = new Uri("https://example.com");
        var error = new InvalidOperationException();
        var failed = new BBCodeNavigationFailedEventArgs(uri, error);

        await Assert.That(ReferenceEquals(failed.Uri, uri) && ReferenceEquals(failed.Exception, error)).IsTrue();
        await Assert.That(() => new BBCodeNavigationFailedEventArgs(null!, error)).Throws<ArgumentNullException>();
        await Assert.That(() => new BBCodeNavigationFailedEventArgs(uri, null!)).Throws<ArgumentNullException>();
    }
}
