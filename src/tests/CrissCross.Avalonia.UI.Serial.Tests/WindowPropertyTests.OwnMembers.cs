// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
#if REACTIVELIST_REACTIVE
using Window = CrissCross.Reactive.Avalonia.UI.Controls.Window;
#else
using Window = CrissCross.Avalonia.UI.Controls.Window;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>Window</c>.</summary>
public sealed partial class WindowPropertyTests
{
    /// <summary>Checks the style key of a window is its own type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task StyleKeyOverride_IsTheTypeOfTheWindow() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static width =>
            {
                Window window = new() { Width = width };
                return window.StyleKey == window.GetType();
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
