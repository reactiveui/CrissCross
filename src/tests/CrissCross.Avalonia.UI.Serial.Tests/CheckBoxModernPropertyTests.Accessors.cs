// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CheckBoxModern</c>.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>Checks an enabled check box keeps its value when its rule for being disabled changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DisabledState_LeavesAnEnabledBoxAlone() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Enum<DisabledState>(), Drawn.Of).Sample(
            static (ticked, state) =>
            {
                CheckBoxModern box = new() { IsChecked = ticked };
                using ControlHost host = new(box);
                box.DisabledState = state;
                return box.IsChecked == ticked;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a check box which is enabled again in time keeps its value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DisabledState_IsNotAppliedToABoxEnabledAgainInTime() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static ticked =>
            {
                CheckBoxModern box = new() { IsChecked = ticked, DisabledState = DisabledState.Checked };
                using ControlHost host = new(box);
                box.IsEnabled = false;
                box.IsEnabled = true;
                return box.IsChecked == ticked;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
