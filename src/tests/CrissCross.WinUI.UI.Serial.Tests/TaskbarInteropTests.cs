// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Interop;
using CrissCross.Reactive.WinUI.UI.TaskBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Interop;
using CrissCross.WinUI.UI.TaskBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the native value of each progress state.</summary>
public sealed class TaskbarInteropTests
{
    /// <summary>Each state has the value that Windows defines for it.</summary>
    /// <param name="state">The progress state.</param>
    /// <param name="expected">The native value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(TaskBarProgressState.None, 0)]
    [Arguments(TaskBarProgressState.Indeterminate, 1)]
    [Arguments(TaskBarProgressState.Normal, 2)]
    [Arguments(TaskBarProgressState.Error, 4)]
    [Arguments(TaskBarProgressState.Paused, 8)]
    public async Task GetNativeState_IsTheValueOfWindows(TaskBarProgressState state, int expected) =>
        await Assert.That(TaskbarInterop.GetNativeState(state)).IsEqualTo(expected);
}
