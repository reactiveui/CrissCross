// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="RxObject"/>.</summary>
public sealed partial class RxObjectTests
{
    /// <summary>Verifies finalizer-path disposal leaves managed disposable ownership intact.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RxObject_FinalizerPathDoesNotDisposeManagedResources()
    {
        using var target = new DisposableProbe();

        target.DisposeAsFinalizerWould();

        await Assert.That(target.IsDisposed).IsFalse();
    }

    /// <summary>Verifies default lifecycle hooks accept complete and pending navigation notifications.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RxObject_DefaultNavigationLifecycleHooksAcceptNotifications()
    {
        using var target = new DisposableProbe();
        using var lifetime = new CompositeDisposable();
        var completed = new ViewModelNavigationEventArgs(target, null, NavigationType.New, null, "reactive-host");
        var pending = new ViewModelNavigatingEventArgs(target, null, NavigationType.New, null, "reactive-host");

        target.WhenNavigatedFrom(completed);
        target.WhenNavigatedTo(completed, lifetime);
        target.WhenNavigating(pending);

        await Assert.That(target.IsDisposed).IsFalse();
    }

    /// <summary>Lets a test run the disposal a finalizer would.</summary>
    internal sealed class DisposableProbe : RxObject
    {
        /// <summary>Releases only what a finalizer may release.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void DisposeAsFinalizerWould() => Dispose(false);
    }
}
