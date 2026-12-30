// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Window = Avalonia.Controls.Window;
#else
using CrissCross.Avalonia.UI.Controls;
using Window = Avalonia.Controls.Window;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="FluentWindowOperations"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("{ToString()}")]
public sealed class FluentWindowOperationsPropertyTests
{
    /// <summary>Any order of changes leaves the hints matching the last one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyExtendedClientArea_FollowsTheLastChange() =>
        await Assert.That(static () => Gen.Bool.Array[1, 8].Sample(
            static changes =>
            {
                var window = new Window();
                foreach (var extend in changes)
                {
                    FluentWindowOperations.ApplyExtendedClientArea(window, extend);
                }

                return window.ExtendClientAreaToDecorationsHint == changes[^1]
                    && window.ExtendClientAreaTitleBarHeightHint < 0 == changes[^1];
            },
            iter: 20,
            threads: 1)).ThrowsNothing();

    /// <summary>Each call gives its own list, so changing one never changes the next.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Backdrop_GivesAFreshList() =>
        await Assert.That(static () => Gen.Int[0, 1].Sample(
            static index =>
            {
                var first = FluentWindowOperations.Backdrop();
                var held = first[index];
                first[index] = default;
                return FluentWindowOperations.Backdrop()[index] == held;
            },
            threads: 1)).ThrowsNothing();
}
