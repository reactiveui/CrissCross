// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Interop;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Interop;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the amounts that <see cref="TaskbarInterop"/> sends to the taskbar.</summary>
public sealed class TaskbarInteropTests
{
    /// <summary>The completed amount stays between zero and the full amount, and an empty total shows nothing.</summary>
    /// <param name="state">The native state.</param>
    /// <param name="current">The completed amount.</param>
    /// <param name="total">The full amount.</param>
    /// <param name="expectedState">The expected state.</param>
    /// <param name="expectedCurrent">The expected completed amount.</param>
    /// <param name="expectedTotal">The expected full amount.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(TaskbarInterop.Normal, 5, 10, TaskbarInterop.Normal, 5, 10)]
    [Arguments(TaskbarInterop.Error, 20, 10, TaskbarInterop.Error, 10, 10)]
    [Arguments(TaskbarInterop.Paused, -1, 10, TaskbarInterop.Paused, 0, 10)]
    [Arguments(TaskbarInterop.Normal, 5, 0, TaskbarInterop.NoProgress, 0, 0)]
    [Arguments(TaskbarInterop.Normal, 5, -10, TaskbarInterop.NoProgress, 0, 0)]
    [Arguments(TaskbarInterop.Indeterminate, 5, 10, TaskbarInterop.Indeterminate, 0, 0)]
    public async Task BoundProgress_KeepsTheAmountsInRange(
        int state,
        int current,
        int total,
        int expectedState,
        int expectedCurrent,
        int expectedTotal) =>
        await Assert.That(TaskbarInterop.BoundProgress(state, current, total)).IsEqualTo(new(expectedState, expectedCurrent, expectedTotal));
}
