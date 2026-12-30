// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Splat;

namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="RxObjectMixins"/>.</summary>
public sealed partial class RxObjectMixinsTests
{
    /// <summary>Verifies build-completion subscriptions replay, receive later signals, and honor disposal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BuildCompletion_ReplaysSignalsAndStopsDisposedSubscriptions()
    {
        using var target = new DisposableProbe();
        var callbackCount = 0;
        var directCallbackCount = 0;
        var subscription = target.BuildCompleteDisposable(() => callbackCount++);
        var replayedCallbackCount = callbackCount;
        target.BuildComplete(() => directCallbackCount++);
        var replayedDirectCallbackCount = directCallbackCount;

        AppLocator.CurrentMutable.SetupComplete();

        var callbackCountAfterSetup = callbackCount;
        var directCallbackCountAfterSetup = directCallbackCount;
        await Assert.That(callbackCountAfterSetup).IsGreaterThan(replayedCallbackCount);
        await Assert.That(directCallbackCountAfterSetup).IsGreaterThan(replayedDirectCallbackCount);

        subscription.Dispose();
        AppLocator.CurrentMutable.SetupComplete();

        await Assert.That(callbackCount).IsEqualTo(callbackCountAfterSetup);
    }

    /// <summary>Verifies build-completion helpers reject missing targets and callbacks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BuildCompletion_RejectsMissingTargetAndCallback()
    {
        IAmBuilt? missingTarget = null;
        using var target = new DisposableProbe();

        await Assert.That(() => missingTarget!.BuildCompleteDisposable(static () => { })).Throws<ArgumentNullException>();
        await Assert.That(() => target.BuildComplete(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => target.BuildCompleteDisposable(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Lets a test run the disposal a finalizer would.</summary>
    internal sealed class DisposableProbe : RxObject
    {
        /// <summary>Releases only what a finalizer may release.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void DisposeAsFinalizerWould() => Dispose(false);
    }
}
