// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Configuration;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the contract of <c>ITrackingAware</c>.</summary>
public sealed class ITrackingAwarePropertyTests
{
    /// <summary>The tracker stores an aware object under the identity it configures.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConfigureTracking_DecidesTheIdentityOfTheStore() =>
        await Assert.That(static () => Gen.Char['a', 'z'].Array[1, 12].Sample(
            static letters =>
            {
                var id = new string(letters);
                var store = new TestStore();
                ITrackingAware settings = new TestAwareSettings(id);
                new Tracker(store).Track(settings);
                ((TestAwareSettings)settings).Change();
                return string.Join(' ', store.ListIds()) == $"{TestAwareSettings.Prefix}.{id}";
            })).ThrowsNothing();
}
