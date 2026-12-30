// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Interop;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Interop;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>TaskbarInterop</c>.</summary>
public sealed class TaskbarInteropPropertyTests
{
    /// <summary>A shown value lies within its total, and no total shows nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BoundProgress_KeepsTheValueInTheTotal() =>
        await Assert.That(static () => Gen.Select(Gen.Int, Gen.Int, Drawn.Of).Sample(static (current, total) =>
        {
            var expected = total <= 0
                ? new TaskbarProgress(TaskbarInterop.NoProgress, 0, 0)
                : new TaskbarProgress(TaskbarInterop.Normal, Math.Clamp(current, 0, total), total);
            return TaskbarInterop.BoundProgress(TaskbarInterop.Normal, current, total) == expected;
        })).ThrowsNothing();
}
