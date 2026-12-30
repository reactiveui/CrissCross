// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Configuration;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Configuration;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Configuration;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>TrackingState</c>.</summary>
public sealed class TrackingStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<TrackingState>[] Members =
    [
        StateChanges.Member(
            static (TrackingState state, Func<object, string>? value) => state with { IdFunc = value },
            static state => state.IdFunc,
            StateValues.OrNull<Func<object, string>>([static _ => string.Empty, static _ => string.Empty])),
        StateChanges.Member(
            static (TrackingState state, Func<object, bool> value) => state with { CanPersistFunc = value },
            static state => state.CanPersistFunc,
            new Func<object, bool>[] { static _ => true, static _ => false }),
        StateChanges.Member(
            static (TrackingState state, Action<object, PropertyOperationData>? value) => state with { ApplyingProperty = value },
            static state => state.ApplyingProperty,
            StateValues.OrNull<Action<object, PropertyOperationData>>([static (_, _) => { }, static (_, _) => { }])),
        StateChanges.Member(
            static (TrackingState state, Action<object, PropertyOperationData>? value) => state with { PersistingProperty = value },
            static state => state.PersistingProperty,
            StateValues.OrNull<Action<object, PropertyOperationData>>([static (_, _) => { }, static (_, _) => { }])),
        StateChanges.Member(
            static (TrackingState state, Action<object>? value) => state with { Applied = value },
            static state => state.Applied,
            StateValues.OrNull<Action<object>>([static _ => { }, static _ => { }])),
        StateChanges.Member(
            static (TrackingState state, Action<object>? value) => state with { Persisted = value },
            static state => state.Persisted,
            StateValues.OrNull<Action<object>>([static _ => { }, static _ => { }])),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(TrackingState), Members)).ThrowsNothing();
}
