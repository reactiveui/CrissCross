// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using DynamicScrollViewer = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollViewer;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using PassiveScrollViewer = CrissCross.Reactive.WinUI.UI.Controls.PassiveScrollViewer;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DynamicScrollViewer = CrissCross.WinUI.UI.Controls.DynamicScrollViewer;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using PassiveScrollViewer = CrissCross.WinUI.UI.Controls.PassiveScrollViewer;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Runs every scroll command of the dynamic and passive scroll viewers once, in a fixed order.</summary>
public sealed partial class DynamicScrollViewerTests
{
    /// <summary>The size of a viewer.</summary>
    private const double ViewSize = 200D;

    /// <summary>The size of the content.</summary>
    private const double ContentSize = 900D;

    /// <summary>How far an offset may be from the expected one, for the rounding to physical pixels.</summary>
    private const double Tolerance = 1D;

    /// <summary>Every command of a <see cref="DynamicScrollViewer"/> moves the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DynamicScrollViewer_Commands_MoveTheContent()
    {
        var viewer = new DynamicScrollViewer
        {
            Width = ViewSize,
            Height = ViewSize,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollMode = ScrollMode.Auto,
            Content = new Grid { Width = ContentSize, Height = ContentSize },
        };
        var stuck = -1;
        await TestWindow.Show(viewer, async () =>
        {
            _ = await TestWindow.WaitUntil(() => viewer.ScrollableHeight > 0D && viewer.ScrollableWidth > 0D);
            Action[] commands =
            [
                viewer.ScrollToBottom, viewer.ScrollToTop, viewer.ScrollToRightEnd, viewer.ScrollToLeftEnd,
                viewer.ScrollToEnd, viewer.ScrollToHome, viewer.LineDown, viewer.LineUp, viewer.LineRight,
                viewer.LineLeft, viewer.PageDown, viewer.PageUp, viewer.PageRight, viewer.PageLeft,
            ];
            stuck = await FirstWithoutMovement(commands, () => new(viewer.HorizontalOffset, viewer.VerticalOffset));
        });

        await Assert.That(stuck).IsEqualTo(-1);
    }

    /// <summary>Every command of a <see cref="PassiveScrollViewer"/> moves the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PassiveScrollViewer_Commands_MoveTheContent()
    {
        var viewer = new PassiveScrollViewer
        {
            Width = ViewSize,
            Height = ViewSize,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollMode = ScrollMode.Auto,
            Content = new Grid { Width = ContentSize, Height = ContentSize },
        };
        var stuck = -1;
        await TestWindow.Show(viewer, async () =>
        {
            _ = await TestWindow.WaitUntil(() => viewer.ScrollableHeight > 0D && viewer.ScrollableWidth > 0D);
            Action[] commands =
            [
                viewer.ScrollToBottom, viewer.ScrollToTop, viewer.ScrollToRightEnd, viewer.ScrollToLeftEnd,
                viewer.ScrollToEnd, viewer.ScrollToHome, viewer.LineDown, viewer.LineUp, viewer.LineRight,
                viewer.LineLeft, viewer.PageDown, viewer.PageUp, viewer.PageRight, viewer.PageLeft,
            ];
            stuck = await FirstWithoutMovement(commands, () => new(viewer.HorizontalOffset, viewer.VerticalOffset));
        });

        await Assert.That(stuck).IsEqualTo(-1);
    }

    /// <summary>Runs commands, each of which should move the content from where the one before left it.</summary>
    /// <param name="commands">The commands.</param>
    /// <param name="position">Reads the offsets.</param>
    /// <returns>The index of the first command that moved nothing, or -1 when all of them moved.</returns>
    private static async Task<int> FirstWithoutMovement(Action[] commands, Func<Position> position)
    {
        for (var index = 0; index < commands.Length; index++)
        {
            var before = position();
            commands[index]();
            if (!await TestWindow.WaitUntil(() => Math.Abs(position().X - before.X) > Tolerance || Math.Abs(position().Y - before.Y) > Tolerance))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>The offsets of a viewer.</summary>
    /// <param name="X">The horizontal offset.</param>
    /// <param name="Y">The vertical offset.</param>
    private readonly record struct Position(double X, double Y);
}
