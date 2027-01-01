// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using CrissCross.Plot;
using CsCheck;
using Cursor = CrissCross.Plot.Cursor;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules shared by the plot controls over generated input.</summary>
public sealed partial class WpfPlotBasePropertyTests
{
    /// <summary>The side of a shown test window.</summary>
    private const int Side = 300;

    /// <summary>The largest generated offset.</summary>
    private const int LargestOffset = 80;

    /// <summary>The largest generated position.</summary>
    private const int LargestPosition = 2000;

    /// <summary>A way to reset a plot.</summary>
    private enum ResetStep
    {
        /// <summary>Reset to a new plot.</summary>
        Fresh = 0,

        /// <summary>Reset to a given plot.</summary>
        Given = 1,

        /// <summary>Reset to the current plot.</summary>
        Same = 2,
    }

    /// <summary>A use of the menu.</summary>
    private enum MenuStep
    {
        /// <summary>Assign no menu.</summary>
        Disable = 0,

        /// <summary>Assign another menu.</summary>
        Replace = 1,

        /// <summary>Ask for the menu at a position.</summary>
        Show = 2,
    }

    /// <summary>Checks resetting follows the last plot given, and keeps the multiplot in step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Plot_Reset_Multiplot_FollowTheLastPlot()
    {
        var done = await ChartGen.Holds(
            Gen.Enum<ResetStep>().Array[0, ChartGen.Longest],
            static operations =>
            {
                var control = new PlotControl();
                var expected = control.Plot;
                var isSame = true;
                foreach (var operation in operations)
                {
                    var previous = control.Plot;
                    if (operation == ResetStep.Fresh)
                    {
                        control.Reset();
                        isSame = isSame && !ReferenceEquals(control.Plot, previous);
                        expected = control.Plot;
                    }
                    else
                    {
                        expected = operation == ResetStep.Given ? new() : expected;
                        control.Reset(expected);
                    }

                    isSame = isSame
                        && ReferenceEquals(control.Plot, expected)
                        && ReferenceEquals(control.Plot.PlotControl, control)
                        && ReferenceEquals(control.Multiplot.Subplots.GetPlot(0), expected);
                }

                Multiplot replacement = new(control.Plot);
                control.Multiplot = replacement;
                return isSame && ReferenceEquals(control.Multiplot, replacement);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the scale is what was set, the detected scale is the display's, and input stays with one processor.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayScale_DetectDisplayScale_UserInputProcessor_GRContext()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Bool, Gen.Float[0.5F, 4F], Drawn.Of),
            static input =>
            {
                var (useOpenGl, scale) = input;
                IWpfPlot control = useOpenGl ? new WpfPlotGL() : new WpfPlot();
                var isDetected = control.DisplayScale.CompareTo(control.DetectDisplayScale()) == 0
                    && control.DetectDisplayScale().CompareTo((float)VisualTreeHelper.GetDpi(control.Host).DpiScaleX) == 0;
                control.DisplayScale = scale;
                var processor = control.UserInputProcessor;
                control.Refresh();
                return isDetected
                    && control.DisplayScale.CompareTo(scale) == 0
                    && ReferenceEquals(control.UserInputProcessor, processor)
                    && control.GRContext is null;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the menu is the one last assigned, a null menu stays off, and requests reach it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Menu_ShowContextMenu_UseTheAssignedMenu()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<MenuStep>(), Gen.Int[-LargestPosition, LargestPosition], Drawn.Of).Array[0, ChartGen.Longest],
            static operations =>
            {
                var control = new PlotControl();
                var first = control.Menu;
                var expected = first;
                List<Pixel> sent = [];
                RecordingMenu recording = new();
                var isSame = first is WpfPlotMenu;
                foreach (var (operation, position) in operations)
                {
                    if (operation != MenuStep.Show)
                    {
                        expected = operation == MenuStep.Disable ? null : recording;
                        control.Menu = expected;
                    }
                    else
                    {
                        Pixel pixel = new(position, position);
                        control.ShowContextMenu(pixel);
                        if (ReferenceEquals(expected, recording))
                        {
                            sent.Add(pixel);
                        }
                    }

                    isSame = isSame && ReferenceEquals(control.Menu, expected);
                }

                var isForwarded = recording.Shown.Count == sent.Count;
                for (var i = 0; isForwarded && i < sent.Count; i++)
                {
                    isForwarded = recording.Shown[i] == sent[i];
                }

                return isSame && isForwarded;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks each plot cursor becomes the matching Windows cursor.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetCursor_MapsEveryCursor()
    {
        var done = await ChartGen.Holds(
            Gen.Enum<Cursor>().Array[1, ChartGen.Longest],
            static cursors =>
            {
                var control = new PlotControl();
                var isSame = true;
                foreach (var cursor in cursors)
                {
                    control.SetCursor(cursor);
                    var expected = cursor switch
                    {
                        Cursor.Arrow => Cursors.Arrow,
                        Cursor.No => Cursors.No,
                        Cursor.Wait => Cursors.Wait,
                        Cursor.Hand => Cursors.Hand,
                        Cursor.Cross => Cursors.Cross,
                        Cursor.SizeAll => Cursors.SizeAll,
                        Cursor.SizeNorthSouth => Cursors.SizeNS,
                        _ => Cursors.SizeWE,
                    };
                    isSame = isSame && ReferenceEquals(control.Cursor, expected);
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks pointer positions are the position on the drawing surface in device pixels, wherever the surface is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerPositions_AreTheSurfacePositionInPixels()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[0, LargestOffset], Gen.Int[0, LargestOffset], Drawn.Of),
            static input =>
            {
                var (left, top) = input;
                var control = new PlotControl { Margin = new(left, top, 0, 0) };
                Window window = new() { Width = Side, Height = Side, Content = control };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    var surface = (FrameworkElement)control.Template.FindName("PART_SKElement", control);
                    var dpi = VisualTreeHelper.GetDpi(surface);
                    var position = Mouse.GetPosition(surface);
                    Pixel expected = new((float)(position.X * dpi.DpiScaleX), (float)(position.Y * dpi.DpiScaleY));
                    MouseEventArgs e = new(Mouse.PrimaryDevice, 0);
                    return control.GetCurrentPlotPixelPosition() == expected && control.GetPlotPixelPosition(e) == expected;
                }
                finally
                {
                    window.Close();
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the conversion behind the pointer positions multiplies by the display scale.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPixel_ScalesGeneratedPositions()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[-LargestPosition, LargestPosition], Gen.Int[-LargestPosition, LargestPosition], Drawn.Of),
            static input =>
            {
                var (x, y) = input;
                var control = new PlotControl();
                var dpi = VisualTreeHelper.GetDpi(control);
                Pixel expected = new((float)(x * dpi.DpiScaleX), (float)(y * dpi.DpiScaleY));
                return control.ToPixel(new(x, y)) == expected;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>A menu that records where it is asked to open.</summary>
    internal sealed class RecordingMenu : IPlotMenu
    {
        /// <inheritdoc/>
        public List<ContextMenuItem> ContextMenuItems { get; } = [];

        /// <summary>Gets the positions asked for.</summary>
        internal List<Pixel> Shown { get; } = [];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Reset() => ContextMenuItems.Clear();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear() => Reset();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(string label, Action<CrissCross.Plot.Plot> action) => ContextMenuItems.Add(new() { Label = label, OnInvoke = action });

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddSeparator() => ContextMenuItems.Add(new() { IsSeparator = true });

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ShowContextMenu(Pixel pixel) => Shown.Add(pixel);
    }
}
