// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.ChoiceControlPropertyFixtures;
using Grid = Avalonia.Controls.Grid;
using StackPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>Checks pressing and dragging over the stars rates them, unless read only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Rating_FollowsThePointer()
    {
        const int Furthest = 140;

        Gen.Select(Gen.Int[1, 6], Gen.Bool, Gen.Bool, Gen.Int[1, Furthest].Array[1, Steps], Drawn.Of).Sample(Rates, iter: Samples, threads: 1);

        await Assert.That(Rates(ExampleStars, true, false, [Second, Fourth, 1])).IsTrue();
    }
}
