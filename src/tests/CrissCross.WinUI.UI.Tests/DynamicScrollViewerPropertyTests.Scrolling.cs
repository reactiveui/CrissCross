// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using DynamicScrollViewer = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollViewer;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using ScrollChangedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ScrollChangedEventArgs;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DynamicScrollViewer = CrissCross.WinUI.UI.Controls.DynamicScrollViewer;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using ScrollChangedEventArgs = CrissCross.WinUI.UI.Controls.ScrollChangedEventArgs;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks where the scrolling members of <c>DynamicScrollViewer</c> leave the view.</summary>
public sealed partial class DynamicScrollViewerPropertyTests
{
    /// <summary>The width and height of the viewer.</summary>
    private const double ViewSize = 200D;

    /// <summary>The distance of one line.</summary>
    private const double Line = 16D;

    /// <summary>The number of ways to scroll.</summary>
    private const int Ways = 19;

    /// <summary>The farthest offset asked for, past either end.</summary>
    private const int Farthest = 1200;

    /// <summary>How far an offset may be from the model, for the rounding to physical pixels.</summary>
    private const double Tolerance = 1D;

    /// <summary>The number of runs, each of which starts from the top.</summary>
    private const int Runs = 6;

    /// <summary>The smallest content, which is still larger than the viewer.</summary>
    private const int SmallestContent = 500;

    /// <summary>The largest content.</summary>
    private const int LargestContent = 1500;

    /// <summary>Verifies every scroll member moves the view as a plain pair of bounded offsets would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollingMembers_FollowAModelOfTheOffsets()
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

        var width = (double)Gen.Int[SmallestContent, LargestContent].Single();
        var height = (double)Gen.Int[SmallestContent, LargestContent].Single();
        var failed = string.Empty;
        var check = async () =>
        {
            var viewer = new DynamicScrollViewer
            {
                Width = ViewSize,
                Height = ViewSize,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollMode = ScrollMode.Auto,
                Content = new Grid { Width = width, Height = height },
            };
            var reported = 0;
            ScrollChangedEventArgs? last = null;
            viewer.ScrollChanged += (_, e) =>
            {
                reported++;
                last = e;
            };
            await TestWindow.Show(viewer, async () =>
            {
                _ = await TestWindow.WaitUntil(() => viewer.ScrollableHeight > 0D && viewer.ScrollableWidth > 0D);
                failed = Sizes(viewer, width, height);
                if (failed.Length > 0)
                {
                    return;
                }

                foreach (var run in runs)
                {
                    failed = await Follow(viewer, run, () => last is null ? 0 : reported);
                    if (failed.Length > 0)
                    {
                        return;
                    }
                }
            });
        };
        await check();

        await Assert.That(failed).IsEqualTo(string.Empty);
    }

    /// <summary>Verifies a viewer with no template reports no size and refuses to move.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChangeView_WithoutATemplate_DoesNothing() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DynamicScrollViewer(),
            Gen.Select(Gen.Int[-Farthest, Farthest], Gen.Int[-Farthest, Farthest], static (x, y) => new XAndY(x, y)),
            static (viewer, offset) =>
            {
                var moved = viewer.ChangeView(offset.X, offset.Y, true);
                viewer.ScrollToEnd();
                viewer.PageDown();
                viewer.LineRight();
                double[] readings =
                [
                    viewer.VerticalOffset,
                    viewer.HorizontalOffset,
                    viewer.ScrollableHeight,
                    viewer.ScrollableWidth,
                    viewer.ViewportHeight,
                    viewer.ViewportWidth,
                    viewer.ExtentHeight,
                    viewer.ExtentWidth,
                ];
                return !moved && Array.TrueForAll(readings, static value => value is 0D);
            })).IsTrue();

    /// <summary>Scrolls a shown viewer from the top left and compares every step with the model.</summary>
    /// <param name="viewer">The viewer.</param>
    /// <param name="run">The steps.</param>
    /// <param name="reports">The number of scroll changes reported so far.</param>
    /// <returns>Empty when every step agrees, or the first that does not.</returns>
    private static async Task<string> Follow(DynamicScrollViewer viewer, WayAndOffset[] run, Func<int> reports)
    {
        viewer.ScrollToHome();
        _ = await TestWindow.WaitUntil(() => Near(viewer, 0D, 0D));
        var x = 0D;
        var y = 0D;
        foreach (var (way, offset) in run)
        {
            var beforeX = x;
            var beforeY = y;
            var before = reports();
            (x, y) = Apply(viewer, way, offset, x, y);
            x = Math.Clamp(x, 0D, viewer.ScrollableWidth);
            y = Math.Clamp(y, 0D, viewer.ScrollableHeight);
            var moved = Math.Abs(x - beforeX) > Tolerance || Math.Abs(y - beforeY) > Tolerance;
            if (!await TestWindow.WaitUntil(() => Near(viewer, x, y) && (!moved || reports() > before)))
            {
                return $"way {way} offset {offset}: expected {x},{y}, at {viewer.HorizontalOffset},{viewer.VerticalOffset}";
            }
        }

        return string.Empty;
    }

    /// <summary>Compares the sizes of a shown viewer with the sizes of its content.</summary>
    /// <param name="viewer">The viewer.</param>
    /// <param name="width">The width of the content.</param>
    /// <param name="height">The height of the content.</param>
    /// <returns>Empty when they agree, or what differs.</returns>
    private static string Sizes(DynamicScrollViewer viewer, double width, double height)
    {
        var agrees = Math.Abs(viewer.ExtentWidth - width) <= Tolerance
            && Math.Abs(viewer.ExtentHeight - height) <= Tolerance
            && Math.Abs(viewer.ScrollableWidth - (viewer.ExtentWidth - viewer.ViewportWidth)) <= Tolerance
            && Math.Abs(viewer.ScrollableHeight - (viewer.ExtentHeight - viewer.ViewportHeight)) <= Tolerance
            && viewer.ComputedVerticalScrollBarVisibility == Visibility.Visible
            && viewer.ComputedHorizontalScrollBarVisibility == Visibility.Visible;
        return agrees
            ? string.Empty
            : $"content {width}x{height}: extent {viewer.ExtentWidth}x{viewer.ExtentHeight}, viewport {viewer.ViewportWidth}x{viewer.ViewportHeight}, "
                + $"scrollable {viewer.ScrollableWidth}x{viewer.ScrollableHeight}, bars {viewer.ComputedHorizontalScrollBarVisibility}/{viewer.ComputedVerticalScrollBarVisibility}";
    }

    /// <summary>Gets whether the view is at the offsets.</summary>
    /// <param name="viewer">The viewer.</param>
    /// <param name="x">The horizontal offset.</param>
    /// <param name="y">The vertical offset.</param>
    /// <returns>Whether both are within the tolerance.</returns>
    private static bool Near(DynamicScrollViewer viewer, double x, double y) =>
        Math.Abs(viewer.HorizontalOffset - x) <= Tolerance && Math.Abs(viewer.VerticalOffset - y) <= Tolerance;

    /// <summary>Scrolls one way, and gives the offsets the model expects before they are bounded.</summary>
    /// <param name="viewer">The viewer.</param>
    /// <param name="way">The way to scroll.</param>
    /// <param name="offset">The offset for the ways that take one.</param>
    /// <param name="x">The horizontal offset before.</param>
    /// <param name="y">The vertical offset before.</param>
    /// <returns>The expected offsets.</returns>
    private static XAndY Apply(DynamicScrollViewer viewer, int way, int offset, double x, double y)
    {
        var width = viewer.ViewportWidth;
        var height = viewer.ViewportHeight;
        var right = viewer.ScrollableWidth;
        var bottom = viewer.ScrollableHeight;
        ScrollXAndY[] ways =
        [
            new(viewer.ScrollToTop, x, 0D),
            new(viewer.ScrollToBottom, x, bottom),
            new(viewer.ScrollToLeftEnd, 0D, y),
            new(viewer.ScrollToRightEnd, right, y),
            new(viewer.ScrollToHome, 0D, 0D),
            new(viewer.ScrollToEnd, right, bottom),
            new(viewer.LineUp, x, y - Line),
            new(viewer.LineDown, x, y + Line),
            new(viewer.LineLeft, x - Line, y),
            new(viewer.LineRight, x + Line, y),
            new(viewer.PageUp, x, y - height),
            new(viewer.PageDown, x, y + height),
            new(viewer.PageLeft, x - width, y),
            new(viewer.PageRight, x + width, y),
            new(() => viewer.ScrollToVerticalOffset(offset), x, offset),
            new(() => viewer.ScrollToHorizontalOffset(offset), offset, y),
            new(() => _ = viewer.ChangeView(offset, null, true), offset, y),
            new(() => _ = viewer.ChangeView(null, offset, true), x, offset),
            new(() => _ = viewer.ChangeView(offset, offset, true), offset, offset),
        ];
        var chosen = ways[way];
        chosen.Scroll();
        return new(chosen.X, chosen.Y);
    }
}
