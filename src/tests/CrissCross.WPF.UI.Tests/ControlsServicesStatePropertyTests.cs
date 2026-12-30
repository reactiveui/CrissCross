// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>ControlsServicesState</c>.</summary>
public sealed class ControlsServicesStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<ControlsServicesState>[] Members =
    [
        StateChanges.Member(
            static (ControlsServicesState state, IServiceProvider? value) => state with { ServiceProvider = value },
            static state => state.ServiceProvider,
            StateValues.OrNull<IServiceProvider>([new System.ComponentModel.Design.ServiceContainer(), new System.ComponentModel.Design.ServiceContainer()])),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(ControlsServicesState), Members)).ThrowsNothing();
}
