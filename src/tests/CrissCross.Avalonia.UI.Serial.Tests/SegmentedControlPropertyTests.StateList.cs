// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.StateListPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SegmentedControl</c>.</summary>
public sealed partial class SegmentedControlPropertyTests
{
    /// <summary>Checks a segmented control's key follows enabled items and keys set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Segments_KeepKeyAndItemTogether()
    {
        Gen.Select(Gen.Int[0, 2], Gen.Bool, Drawn.Of).Array[0, Most].Sample(Selects, threads: 1);

        await Assert.That(Selects([new(0, true), new(1, true)])).IsTrue();
    }
}
