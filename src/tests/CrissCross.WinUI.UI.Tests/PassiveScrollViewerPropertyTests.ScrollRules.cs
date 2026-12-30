// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks where the scrolling members of <c>PassiveScrollViewer</c> leave the view.</summary>
public sealed partial class PassiveScrollViewerPropertyTests
{
    /// <summary>The width and height of the viewer.</summary>
    private const double ViewSize = 100D;

    /// <summary>The width and height of the content.</summary>
    private const double ContentSize = 1000D;

    /// <summary>The distance of one line.</summary>
    private const double Line = 16D;

    /// <summary>The number of ways to scroll.</summary>
    private const int Ways = 19;

    /// <summary>The farthest offset asked for, past either end.</summary>
    private const int Farthest = 1200;

    /// <summary>How far an offset may be from the model, for the rounding to physical pixels.</summary>
    private const double Tolerance = 1D;

    /// <summary>The number of runs, each of which opens a window.</summary>
    private const int Runs = 8;

    /// <summary>Verifies every scroll member moves the view as a plain pair of bounded offsets would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scrolling_FollowsAModelOfTheOffsets()
    {
        var steps = Gen.Select(
            Gen.Int[0, Ways - 1],
            Gen.Int[-Farthest, Farthest],
            static (way, offset) => new WayAndOffset(way, offset)).Array[1, 12];
        List<WayAndOffset[]> runs = [];
        for (var run = 0; run < Runs; run++)
        {
            runs.Add(steps.Single());
        }

        var failed = string.Empty;
        var check = async () =>
        {
            var viewer = new PassiveScrollViewer
            {
                Width = ViewSize,
                Height = ViewSize,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollMode = ScrollMode.Auto,
                Content = new Grid { Width = ContentSize, Height = ContentSize },
            };
            var reported = 0;
            viewer.ScrollChanged += (_, _) => reported++;
            await TestWindow.Show(viewer, async () =>
            {
                _ = await TestWindow.WaitUntil(() => viewer.ScrollableHeight > 0D && viewer.ScrollableWidth > 0D);
                foreach (var run in runs)
                {
                    viewer.ScrollToHome();
                    _ = await TestWindow.WaitUntil(() => Near(viewer, 0D, 0D));
                    var x = 0D;
                    var y = 0D;
                    foreach (var (way, offset) in run)
                    {
                        var before = new XYAndReported(x, y, reported);
                        (x, y) = Apply(viewer, way, offset, x, y);
                        x = Math.Clamp(x, 0D, viewer.ScrollableWidth);
                        y = Math.Clamp(y, 0D, viewer.ScrollableHeight);
                        var moved = Math.Abs(x - before.X) > Tolerance || Math.Abs(y - before.Y) > Tolerance;
                        if (await TestWindow.WaitUntil(() => Near(viewer, x, y) && (!moved || reported > before.Reported)))
                        {
                            continue;
                        }

                        failed = $"way {way} offset {offset}: expected {x},{y}, at {viewer.HorizontalOffset},{viewer.VerticalOffset}";
                        return;
                    }
                }
            });
        };
        await check();

        await Assert.That(failed).IsEqualTo(string.Empty);
    }

    /// <summary>Gets whether the view is at the offsets.</summary>
    /// <param name="viewer">The viewer.</param>
    /// <param name="x">The horizontal offset.</param>
    /// <param name="y">The vertical offset.</param>
    /// <returns>Whether both are within the tolerance.</returns>
    private static bool Near(PassiveScrollViewer viewer, double x, double y) =>
        Math.Abs(viewer.HorizontalOffset - x) <= Tolerance && Math.Abs(viewer.VerticalOffset - y) <= Tolerance;

    /// <summary>Scrolls one way, and gives the offsets the model expects before they are bounded.</summary>
    /// <param name="viewer">The viewer.</param>
    /// <param name="way">The way to scroll.</param>
    /// <param name="offset">The offset for the ways that take one.</param>
    /// <param name="x">The horizontal offset before.</param>
    /// <param name="y">The vertical offset before.</param>
    /// <returns>The expected offsets.</returns>
    private static XAndY Apply(PassiveScrollViewer viewer, int way, int offset, double x, double y)
    {
        var width = viewer.ViewportWidth;
        var height = viewer.ViewportHeight;
        var right = viewer.ScrollableWidth;
        var bottom = viewer.ScrollableHeight;
        ScrollXAndY[] ways =
        [
            new ScrollXAndY(viewer.ScrollToTop, x, 0D),
            new ScrollXAndY(viewer.ScrollToBottom, x, bottom),
            new ScrollXAndY(viewer.ScrollToLeftEnd, 0D, y),
            new ScrollXAndY(viewer.ScrollToRightEnd, right, y),
            new ScrollXAndY(viewer.ScrollToHome, 0D, 0D),
            new ScrollXAndY(viewer.ScrollToEnd, right, bottom),
            new ScrollXAndY(viewer.LineUp, x, y - Line),
            new ScrollXAndY(viewer.LineDown, x, y + Line),
            new ScrollXAndY(viewer.LineLeft, x - Line, y),
            new ScrollXAndY(viewer.LineRight, x + Line, y),
            new ScrollXAndY(viewer.PageUp, x, y - height),
            new ScrollXAndY(viewer.PageDown, x, y + height),
            new ScrollXAndY(viewer.PageLeft, x - width, y),
            new ScrollXAndY(viewer.PageRight, x + width, y),
            new ScrollXAndY(() => viewer.ScrollToVerticalOffset(offset), x, offset),
            new ScrollXAndY(() => viewer.ScrollToHorizontalOffset(offset), offset, y),
            new ScrollXAndY(() => _ = viewer.ChangeView(offset, null, true), offset, y),
            new ScrollXAndY(() => _ = viewer.ChangeView(null, offset, true), x, offset),
            new ScrollXAndY(() => _ = viewer.ChangeView(offset, offset, true), offset, offset),
        ];
        var chosen = ways[way];
        chosen.Scroll();
        return new (chosen.X, chosen.Y);
    }
}
