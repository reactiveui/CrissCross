// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks where a <see cref="PassiveScrollViewer"/> sends wheel input.</summary>
public sealed class PassiveScrollViewerTests
{
    /// <summary>The parent gets the input when the viewer cannot scroll, or at an edge when spilling is on.</summary>
    /// <param name="isScrollingDisabled">Whether scrolling is off.</param>
    /// <param name="scrollableHeight">The largest offset.</param>
    /// <param name="verticalOffset">The current offset.</param>
    /// <param name="wheelDelta">The wheel movement.</param>
    /// <param name="isSpillEnabled">Whether input at an edge continues to the parent.</param>
    /// <param name="expected">Whether the parent gets the input.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, 500D, 100D, 120, false, true)]
    [Arguments(false, 0D, 0D, 120, false, true)]
    [Arguments(false, 500D, 0D, 120, true, true)]
    [Arguments(false, 500D, 0D, 120, false, false)]
    [Arguments(false, 500D, 0D, -120, true, false)]
    [Arguments(false, 500D, 500D, -120, true, true)]
    [Arguments(false, 500D, 500D, -120, false, false)]
    [Arguments(false, 500D, 500D, 120, true, false)]
    [Arguments(false, 500D, 100D, 120, true, false)]
    [Arguments(false, 500D, 100D, -120, true, false)]
    [Arguments(false, 500D, 0D, 0, true, false)]
    public async Task ShouldPassWheelToParent_DependsOnTheEdge(
        bool isScrollingDisabled,
        double scrollableHeight,
        double verticalOffset,
        int wheelDelta,
        bool isSpillEnabled,
        bool expected) =>
        await Assert.That(CrissCross.ControlRules.ScrollRules.PassesWheelToParent(
            isScrollingDisabled,
            scrollableHeight,
            verticalOffset,
            wheelDelta,
            isSpillEnabled)).IsEqualTo(expected);

    /// <summary>Each way to scroll moves the view, and the handlers hear about it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Scrolling_MovesTheViewAndReports()
    {
        const double size = 100D;
        const double large = 1000D;
        var seen = string.Empty;
        var content = new Grid { Width = large, Height = large };
        var viewer = new PassiveScrollViewer { Width = size, Height = size, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, Content = content };
        var changes = 0;
        viewer.ScrollChanged += (_, _) => changes++;
        var early = $"{viewer.VerticalOffset} {viewer.HorizontalOffset} {viewer.ScrollableHeight} {viewer.ScrollableWidth} "
            + $"{viewer.ViewportHeight} {viewer.ViewportWidth} {viewer.ExtentHeight} {viewer.ExtentWidth} {viewer.ChangeView(null, null, true)}";
        await TestWindow.Show(viewer, async () =>
        {
            _ = await TestWindow.WaitUntil(() => viewer.ScrollableHeight > 0D);
            var sizes = viewer.ViewportHeight > 0D && viewer.ViewportWidth > 0D && viewer.ExtentHeight >= large && viewer.ExtentWidth >= large;
            List<bool> moves = [];
            moves.Add(await Moves(viewer, viewer.ScrollToBottom));
            moves.Add(await Moves(viewer, viewer.ScrollToTop));
            moves.Add(await Moves(viewer, viewer.ScrollToRightEnd));
            moves.Add(await Moves(viewer, viewer.ScrollToLeftEnd));
            moves.Add(await Moves(viewer, viewer.ScrollToEnd));
            moves.Add(await Moves(viewer, viewer.ScrollToHome));
            moves.Add(await Moves(viewer, viewer.LineDown));
            moves.Add(await Moves(viewer, viewer.LineUp));
            moves.Add(await Moves(viewer, viewer.LineRight));
            moves.Add(await Moves(viewer, viewer.LineLeft));
            moves.Add(await Moves(viewer, viewer.PageDown));
            moves.Add(await Moves(viewer, viewer.PageUp));
            moves.Add(await Moves(viewer, viewer.PageRight));
            moves.Add(await Moves(viewer, viewer.PageLeft));
            moves.Add(await Moves(viewer, () => viewer.ScrollToVerticalOffset(-size)) || viewer.VerticalOffset == 0D);
            viewer.IsScrollSpillEnabled = false;
            viewer.VerticalScrollMode = ScrollMode.Disabled;
            viewer.HorizontalScrollMode = ScrollMode.Disabled;
            viewer.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
            var bars = await TestWindow.WaitUntil(() => viewer.ComputedVerticalScrollBarVisibility == Visibility.Collapsed);
            _ = viewer.ApplyTemplate();
            viewer.Template = (ControlTemplate)XamlReader.Load("<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Grid /></ControlTemplate>");
            _ = viewer.ApplyTemplate();
            viewer.VerticalScrollMode = ScrollMode.Auto;
            seen = $"{sizes} {bars} {moves.TrueForAll(static moved => moved)} {changes > 0} {viewer.VerticalOffset}";
        });
        seen = $"{early}|{seen}";

        await Assert.That(seen).IsEqualTo("0 0 0 0 0 0 0 0 False|True True True True 0");
    }

    /// <summary>Scrolls, and waits until the viewer has moved.</summary>
    /// <param name="viewer">The viewer.</param>
    /// <param name="scroll">The way to scroll.</param>
    /// <returns>Whether it moved.</returns>
    private static async Task<bool> Moves(PassiveScrollViewer viewer, Action scroll)
    {
        var from = new HorizontalOffsetAndVerticalOffset(viewer.HorizontalOffset, viewer.VerticalOffset);
        scroll();
        return await TestWindow.WaitUntil(() => new HorizontalOffsetAndVerticalOffset(viewer.HorizontalOffset, viewer.VerticalOffset) != from);
    }
}
