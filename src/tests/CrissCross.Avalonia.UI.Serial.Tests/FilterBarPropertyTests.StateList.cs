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

/// <summary>Tests for <c>FilterBar</c>.</summary>
public sealed partial class FilterBarPropertyTests
{
    /// <summary>Checks each list shows the items of its latest state, and nothing without one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Lists_ShowTheItemsOfTheirState()
    {
        Gen.Select(Gen.Int[0, Most].Array[1, Most], Gen.Bool, Drawn.Of).Sample(Shows, threads: 1);

        await Assert.That(Shows([1, 0], true)).IsTrue();
    }
}
