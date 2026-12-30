// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Exercises the single instance guard. Named events are process-wide, so every name is unique.</summary>
public sealed class MakeTests
{
    /// <summary>Verifies only the first claim of a name succeeds and a later claim signals the holder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryClaimInstance_NameAlreadyHeld_SignalsTheHolderAndFails()
    {
        var name = Guid.NewGuid().ToString("N");
        using var holder = new EventWaitHandle(false, EventResetMode.AutoReset, name);

        var claimed = Make.TryClaimInstance(name, null);
        var signaled = holder.WaitOne(TimeSpan.Zero);

        await Assert.That(claimed).IsFalse();
        await Assert.That(signaled).IsTrue();
        await Assert.That(() => Make.ClaimOrThrow(name, null)).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies a new name is claimed and stays claimed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClaimOrThrow_NewName_HoldsTheName()
    {
        var name = Guid.NewGuid().ToString("N");

        Make.ClaimOrThrow(name, null);

        await Assert.That(Make.TryClaimInstance(name, null)).IsFalse();
    }

    /// <summary>Verifies a process that has made its claim does not claim another name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SingleInstance_CalledTwiceInOneProcess_DoesNotClaimTheSecondName()
    {
        var first = Guid.NewGuid().ToString("N");
        var second = Guid.NewGuid().ToString("N");

        Make.SingleInstance(first);
        Make.SingleInstance(second, uniquePerUser: false);

        var secondName = Make.BuildEventName(second, false, Environment.MachineName, Environment.UserDomainName, Environment.UserName);
        await Assert.That(Make.TryClaimInstance(secondName, null)).IsTrue();
    }
}
