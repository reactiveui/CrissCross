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

/// <summary>Tests for <c>StatusBar</c>.</summary>
public sealed class StatusBarPropertyTests
{
    /// <summary>Checks a new status bar lays its children in one row.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task StatusBar_StartsInOneRow() =>
        await Assert.That(static () => Gen.Int[0, Registration.Samples].Sample(
            static children =>
            {
                StatusBar bar = new();
                for (var i = 0; i < children; i++)
                {
                    bar.Children.Add(new Button());
                }

                return bar.Orientation == global::Avalonia.Layout.Orientation.Horizontal && bar.Children.Count == children;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
