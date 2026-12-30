// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.NavigationServiceHistoryPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Grid = Avalonia.Controls.Grid;
using StackPanel = Avalonia.Controls.StackPanel;
using TextBlock = Avalonia.Controls.TextBlock;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Checks pages, the back button and the events follow the journal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Navigation_FollowsAModelOfItsJournal()
    {
        var step = Gen.Select(Gen.Int[0, Kinds - 1], Gen.Int[0, Pages - 1], Gen.Bool, Drawn.Of);

        Gen.Select(Gen.Bool, step.Array[0, Operations], Drawn.Of).Sample(
            Follows,
            threads: 1);

        await Assert.That(Follows(true, [])).IsTrue();
    }
}
