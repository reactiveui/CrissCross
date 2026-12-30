// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="LinkStart"/>.</summary>
public sealed class LinkStartTests
{
    /// <summary>The debugger category the tests use.</summary>
    private const string Category = "test";

    /// <summary>Checks an absolute address is opened through the shell.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Open_AnAbsoluteAddress_StartsIt()
    {
        List<ProcessStartInfo> started = [];

        LinkStart.Open("https://example.com/a b", started.Add, Category);

        await Assert.That(started.Count).IsEqualTo(1);
        await Assert.That(started[0].FileName).IsEqualTo("https://example.com/a%20b");
        await Assert.That(started[0].UseShellExecute).IsTrue();
    }

    /// <summary>Checks text that is no absolute address starts nothing.</summary>
    /// <param name="address">The text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("not an address")]
    public async Task Open_OtherText_StartsNothing(string? address)
    {
        List<ProcessStartInfo> started = [];

        LinkStart.Open(address, started.Add, Category);

        await Assert.That(started).IsEmpty();
    }

    /// <summary>Checks a start that fails is not passed on to the caller.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Open_WhenTheStartFails_DoesNotThrow() =>
        await Assert.That(static () => LinkStart.Open("https://example.com", static _ => throw new InvalidOperationException(), Category))
            .ThrowsNothing();
}
