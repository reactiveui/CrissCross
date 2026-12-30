// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Checks <see cref="Make"/>.</summary>
public sealed class MakeTests
{
    /// <summary>Checks only the per-user name carries the user.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task InstanceEventName_IncludesUserOnlyWhenAsked()
    {
        await Assert.That(Make.InstanceEventName("app", true, "machine", "domain", "user")).IsEqualTo("app-machine-domain-user");
        await Assert.That(Make.InstanceEventName("app", false, "machine", "domain", "user")).IsEqualTo("app-machine");
    }

    /// <summary>Checks a second claim fails and signals the first owner.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ClaimInstance_SecondClaimSignalsTheOwner()
    {
        var eventName = TestHosts.UniqueName();
        using var first = Make.ClaimInstance(eventName);

        await Assert.That(() => Make.ClaimInstance(eventName)).Throws<InvalidOperationException>();
        await Assert.That(first.WaitOne(0)).IsTrue();
    }
}
