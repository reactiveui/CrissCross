// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif
using static CrissCross.Avalonia.UI.Tests.ControlEdgePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ControlExtensions</c>.</summary>
public sealed partial class ControlExtensionsPropertyTests
{
    /// <summary>Checks a control's bounds relative to its root move with its offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BoundsRelativeToRoot_FollowTheOffset()
    {
        Gen.Select(Gen.Int[0, Farthest], Gen.Int[0, Farthest], Drawn.Of).Sample(
            static (x, y) =>
            {
                var child = new global::Avalonia.Controls.Border { Width = x + 1, Height = y + 1 };
                var alone = child.GetBoundsRelativeToRoot();
                var canvas = new global::Avalonia.Controls.Canvas { Children = { child } };
                global::Avalonia.Controls.Canvas.SetLeft(child, x);
                global::Avalonia.Controls.Canvas.SetTop(child, y);
                canvas.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
                canvas.Arrange(new(0, 0, Farthest + Farthest, Farthest + Farthest));
                return alone == default && child.GetBoundsRelativeToRoot() == new Rect(x, y, x + 1, y + 1);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new global::Avalonia.Controls.Border().GetBoundsRelativeToRoot()).IsEqualTo(default(Rect));
    }
}
