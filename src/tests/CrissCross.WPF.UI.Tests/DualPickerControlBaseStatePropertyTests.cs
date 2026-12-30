// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>DualPickerControlBaseState</c>.</summary>
public sealed class DualPickerControlBaseStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<DualPickerControlBaseState>[] Members =
    [
        StateChanges.Member(
            static (DualPickerControlBaseState state, SecondColorDecorator value) => state with { SecondColorDecorator = value },
            static state => state.SecondColorDecorator,
            StateValues.Instances<SecondColorDecorator>()),
        StateChanges.Member(
            static (DualPickerControlBaseState state, HintColorDecorator value) => state with { HintColorDecorator = value },
            static state => state.HintColorDecorator,
            StateValues.Instances<HintColorDecorator>()),
        StateChanges.Member(
            static (DualPickerControlBaseState state, bool value) => state with { IgnoreSecondaryColorChange = value },
            static state => state.IgnoreSecondaryColorChange,
            [false, true]),
        StateChanges.Member(
            static (DualPickerControlBaseState state, bool value) => state with { IgnoreSecondaryColorPropertyChange = value },
            static state => state.IgnoreSecondaryColorPropertyChange,
            [false, true]),
        StateChanges.Member(
            static (DualPickerControlBaseState state, bool value) => state with { IgnoreHintNotifyableColorChange = value },
            static state => state.IgnoreHintNotifyableColorChange,
            [false, true]),
        StateChanges.Member(
            static (DualPickerControlBaseState state, bool value) => state with { IgnoreHintColorPropertyChange = value },
            static state => state.IgnoreHintColorPropertyChange,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(DualPickerControlBaseState), Members)).ThrowsNothing();
}
