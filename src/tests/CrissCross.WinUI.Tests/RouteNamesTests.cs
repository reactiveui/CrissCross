// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Checks <c>RouteNames</c>.</summary>
public sealed class RouteNamesTests
{
    /// <summary>Checks the order of preference between the names.</summary>
    /// <param name="hostName">The explicit name.</param>
    /// <param name="controlName">The XAML name.</param>
    /// <param name="expected">The chosen name.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments("host", "control", "host")]
    [Arguments(null, "control", "control")]
    [Arguments(" ", "control", "control")]
    [Arguments("", "", "fallback")]
    [Arguments(null, null, "fallback")]
    public async Task Select_PrefersHostThenControl(string? hostName, string? controlName, string expected) =>
        await Assert.That(RouteNames.Select(hostName, controlName, "fallback")).IsEqualTo(expected);
}
