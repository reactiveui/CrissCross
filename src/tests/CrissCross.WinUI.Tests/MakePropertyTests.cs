// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Property checks for <see cref="Make"/>.</summary>
public sealed partial class MakePropertyTests
{
    /// <summary>Checks the event name is built from its parts.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task InstanceEventName_JoinsItsParts()
    {
        var part = Gen.String[Gen.Char.AlphaNumeric, 1, 8];

        await Gen.Select(part, part, part, part, Gen.Bool, Drawn.Of)
            .SampleAsync(static input =>
            {
                var (appName, machine, domain, user, perUser) = input;
                string[] parts = perUser ? [appName, machine, domain, user] : [appName, machine];
                return Task.FromResult(Make.InstanceEventName(appName, perUser, machine, domain, user) == string.Join('-', parts));
            });
    }

    /// <summary>Checks any free name can be claimed once, and a second claim signals the owner.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ClaimInstance_OnlyOneOwnerPerName() =>
        Gen.String[Gen.Char.AlphaNumeric, 0, 30]
            .SampleAsync(static suffix =>
            {
                var eventName = TestHosts.UniqueName() + suffix;
                using var first = Make.ClaimInstance(eventName);
                return Task.FromResult(Rejects(() => Make.ClaimInstance(eventName).Dispose(), true) && first.WaitOne(0));
            });
}
