// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using DynamicScrollBar = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollBar;
using DynamicScrollViewer = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollViewer;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DynamicScrollBar = CrissCross.WinUI.UI.Controls.DynamicScrollBar;
using DynamicScrollViewer = CrissCross.WinUI.UI.Controls.DynamicScrollViewer;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks single scroll commands of <c>DynamicScrollViewer</c> and its scroll bars.</summary>
public sealed partial class DynamicScrollViewerTests
{
    /// <summary>The offset to start from.</summary>
    private const double Start = 300D;

    /// <summary>The distance of a line.</summary>
    private const double Line = 16D;

    /// <summary>A line down and a page up or to the left move by a line and by the visible length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineDownAndPageUpAndPageLeft_MoveByALineAndByTheViewport()
    {
        var viewer = CreateViewer();
        var down = false;
        var up = false;
        var left = false;
        await TestWindow.Show(viewer, async () =>
        {
            _ = await TestWindow.WaitUntil(() => viewer.ScrollableHeight > Start && viewer.ScrollableWidth > Start);
            _ = viewer.ChangeView(Start, Start, true);
            _ = await TestWindow.WaitUntil(() => Near(viewer.VerticalOffset, Start) && Near(viewer.HorizontalOffset, Start));

            viewer.LineDown();
            down = await TestWindow.WaitUntil(() => Near(viewer.VerticalOffset, Start + Line));
            var height = viewer.ViewportHeight;
            viewer.PageUp();
            up = await TestWindow.WaitUntil(() => Near(viewer.VerticalOffset, Start + Line - height));
            var width = viewer.ViewportWidth;
            viewer.PageLeft();
            left = await TestWindow.WaitUntil(() => Near(viewer.HorizontalOffset, Start - width));
        });

        await Assert.That(down).IsTrue();
        await Assert.That(up).IsTrue();
        await Assert.That(left).IsTrue();
    }

    /// <summary>A line up moves by a line, and scrolling to the right end goes as far as the content reaches.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineUpAndScrollToRightEnd_MoveByALineAndToTheEnd()
    {
        var viewer = CreateViewer();
        var up = false;
        var right = false;
        await TestWindow.Show(viewer, async () =>
        {
            _ = await TestWindow.WaitUntil(() => viewer.ScrollableHeight > Start && viewer.ScrollableWidth > Start);
            _ = viewer.ChangeView(Start, Start, true);
            _ = await TestWindow.WaitUntil(() => Near(viewer.VerticalOffset, Start));

            viewer.LineUp();
            up = await TestWindow.WaitUntil(() => Near(viewer.VerticalOffset, Start - Line));
            viewer.ScrollToRightEnd();
            right = await TestWindow.WaitUntil(() => Near(viewer.HorizontalOffset, viewer.ScrollableWidth));
        });

        await Assert.That(up).IsTrue();
        await Assert.That(right).IsTrue();
    }

    /// <summary>A scroll in either bar moves the content to the chosen position, and a replaced template lets the old bars go.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollBars_MoveTheContentUntilTheTemplateIsReplaced()
    {
        var viewer = CreateViewer();
        var moved = false;
        var kept = false;
        await TestWindow.Show(viewer, async () =>
        {
            _ = await TestWindow.WaitUntil(() => viewer.ScrollableHeight > Start && viewer.ScrollableWidth > Start);
            var vertical = TestWindow.Find<DynamicScrollBar>(viewer, "PART_VerticalScrollBar")!;
            var horizontal = TestWindow.Find<DynamicScrollBar>(viewer, "PART_HorizontalScrollBar")!;
            _ = viewer.ChangeView(Start, Start, true);
            _ = await TestWindow.WaitUntil(() => Near(viewer.VerticalOffset, Start) && Near(viewer.HorizontalOffset, Start));

            // The data of a scroll that nothing filled in asks for the start of the content.
            DynamicScrollBar.Scrolled(vertical, 0D, new());
            DynamicScrollBar.Scrolled(horizontal, 0D, new());
            moved = await TestWindow.WaitUntil(() => Near(viewer.VerticalOffset, 0D) && Near(viewer.HorizontalOffset, 0D));

            viewer.Template = (ControlTemplate)XamlReader.Load(
                "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" TargetType=\"ContentControl\"><Grid/></ControlTemplate>");
            _ = viewer.ApplyTemplate();
            viewer.UpdateLayout();
            DynamicScrollBar.Scrolled(vertical, 0D, new());
            DynamicScrollBar.Scrolled(horizontal, 0D, new());
            kept = viewer.ScrollableHeight is 0D;
        });

        await Assert.That(moved).IsTrue();
        await Assert.That(kept).IsTrue();
    }

    /// <summary>Creates a viewer whose content can scroll both ways.</summary>
    /// <returns>The viewer.</returns>
    private static DynamicScrollViewer CreateViewer() => new()
    {
        Width = ViewSize,
        Height = ViewSize,
        HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
        HorizontalScrollMode = ScrollMode.Auto,
        Content = new Grid { Width = ContentSize, Height = ContentSize },
    };

    /// <summary>Compares two offsets.</summary>
    /// <param name="actual">The offset.</param>
    /// <param name="expected">The expected offset.</param>
    /// <returns>Whether they are within the tolerance.</returns>
    private static bool Near(double actual, double expected) => Math.Abs(actual - expected) <= Tolerance;
}
