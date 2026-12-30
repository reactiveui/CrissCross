// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="LinkLaunching"/> with a launcher that fails in each documented way.</summary>
public sealed class LinkLaunchingTests
{
    /// <summary>The result code of an unspecified COM failure.</summary>
    private const int UnspecifiedFailure = unchecked((int)0x80004005);

    /// <summary>The link used by the checks.</summary>
    private static readonly Uri Link = new("https://example.com/");

    /// <summary>A launcher that Windows refuses is reported, not thrown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenAsync_ARefusedLaunch_IsNotThrown()
    {
        // The runtime raises the COM failure, as it does when Windows refuses the link.
        var refused = await LinkLaunching.OpenAsync(Link, static _ => throw Marshal.GetExceptionForHR(UnspecifiedFailure)!);
        var denied = await LinkLaunching.OpenAsync(Link, static _ => throw new UnauthorizedAccessException());
        var invalid = await LinkLaunching.OpenAsync(Link, static _ => throw new ArgumentException("link"));

        await Assert.That(new RefusedDeniedAndInvalid(refused, denied, invalid)).IsEqualTo(new(false, false, false));
    }

    /// <summary>A failure of another kind reaches the caller.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenAsync_AnUnexpectedFailure_ReachesTheCaller() =>
        await Assert.That(static () => LinkLaunching.OpenAsync(Link, static _ => throw new InvalidOperationException()))
            .Throws<InvalidOperationException>();
}
