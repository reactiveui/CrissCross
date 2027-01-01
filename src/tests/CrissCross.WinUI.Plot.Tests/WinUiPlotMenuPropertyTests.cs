// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml.Controls;
using TUnit.Core.Executors;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Property tests for <see cref="WinUiPlotMenu"/>.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class WinUiPlotMenuPropertyTests
{
    /// <summary>The number of items a new menu has.</summary>
    private const int DefaultItems = 4;

    /// <summary>The most steps in one run.</summary>
    private const int MostSteps = 10;

    /// <summary>The step that adds an item.</summary>
    private const int AddItem = 0;

    /// <summary>The step that adds a separator.</summary>
    private const int AddSeparator = 1;

    /// <summary>The step that removes every item.</summary>
    private const int ClearItems = 2;

    /// <summary>The step that puts the default items back.</summary>
    private const int ResetItems = 3;

    /// <summary>The furthest a point or an axis limit is from zero.</summary>
    private const double Furthest = 1_000;

    /// <summary>The most points in one plot.</summary>
    private const int MostPoints = 8;

    /// <summary>The furthest the pointer is from the corner of the control, along one side.</summary>
    private const float FurthestPixel = 500;

    /// <summary>The number of places tried in a window.</summary>
    private const int Places = 20;

    /// <summary>Any label of a menu item.</summary>
    private static readonly Gen<string> Labels = Gen.String[Gen.Char['a', 'z'], 1, MostSteps];

    /// <summary>Checks the items follow any run of adding, separating, clearing and resetting, and the menu built from them has one entry for each.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddAndAddSeparatorAndClearAndReset_KeepTheItemsThatGetContextMenuBuilds()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[AddItem, ResetItems], Labels, Drawn.Of).Array[0, MostSteps], static steps =>
        {
            WinUiPlot control = new();
            var menu = new WinUiPlotMenu(control);
            List<string?> expected = [.. DefaultLabels(menu)];
            foreach (var (step, label) in steps)
            {
                Apply(menu, expected, step, label);
                if (!Matches(menu.ContextMenuItems, expected) || !Matches(menu.GetContextMenu(control.Plot), expected))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the default items are the same four on every menu, whatever items it holds, and the file name and the item list are kept as set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetDefaultContextMenuItemsAndDefaultSaveImageFilenameAndContextMenuItems_DoNotDependOnTheItemsHeld()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Labels.Array[0, MostSteps], Labels, Drawn.Of), static input =>
        {
            var menu = new WinUiPlotMenu(new());
            List<ContextMenuItem> items = [];
            menu.ContextMenuItems = items;
            foreach (var label in input.First)
            {
                menu.Add(label, static _ => { });
            }

            menu.DefaultSaveImageFilename = input.Second;
            var defaults = menu.GetDefaultContextMenuItems();
            return ReferenceEquals(menu.ContextMenuItems, items)
                && items.Count == input.First.Length
                && menu.DefaultSaveImageFilename == input.Second
                && defaults.Length == DefaultItems
                && Array.TrueForAll(defaults, static item => !item.IsSeparator && item.Label.Length > 0 && item.OnInvoke is not null);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks autoscaling brings every point of any data inside the axis limits, wherever the limits were.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Autoscale_BringsEveryPointInsideTheLimits()
    {
        var values = Gen.Double[-Furthest, Furthest];
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(Gen.Select(values, values, Drawn.Of).Array[1, MostPoints], Gen.Double[1, Furthest], Drawn.Of),
            static input =>
            {
                WinUiPlot control = new();
                var menu = new WinUiPlotMenu(control);
                foreach (var (x, y) in input.First)
                {
                    _ = control.Plot.Add.Scatter(x, y);
                }

                control.Plot.Axes.SetLimits(Furthest, Furthest + input.Second, Furthest, Furthest + input.Second);
                menu.Autoscale(control.Plot);
                var limits = control.Plot.Axes.GetLimits();
                return Array.TrueForAll(input.First, point =>
                    point.First >= limits.Left && point.First <= limits.Right && point.Second >= limits.Bottom && point.Second <= limits.Top);
            });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a plot opened in a new window is the plot that was asked for, under the title of the viewer, for any plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenInNewWindow_LaunchesTheViewerWithThePlotAsked()
    {
        // One window stands for every viewer, so the property does not open a window for each plot it tries.
        var viewer = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, MostSteps], plots =>
        {
            WinUiPlot control = new();
            List<PlotModel> launched = [];
            string? title = null;
            WinUiPlotMenu menu = new(control, (plot, name) =>
            {
                launched.Add(plot);
                title = name;
                return viewer;
            });
            List<PlotModel> asked = [];
            for (var i = 0; i < plots; i++)
            {
                PlotModel plot = new();
                asked.Add(plot);
                menu.OpenInNewWindow(plot);
            }

            return title == "Interactive Plot" && launched.Count == plots && launched.TrueForAll(plot => ReferenceEquals(plot, asked[launched.IndexOf(plot)]));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a plot that was never drawn has no picture to copy, whatever it holds, so asking to copy it changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyToClipboard_CopiesNothingOfAPlotThatWasNeverDrawn()
    {
        List<double[]> samples = [];
        _ = PropertyCheck.HoldsForSlowRule(Gen.Double[-Furthest, Furthest].Array[0, MostPoints], data =>
        {
            samples.Add(data);
            return true;
        });
        var menu = new WinUiPlotMenu(new());
        var copied = 0;
        foreach (var data in samples)
        {
            using PlotModel plot = new();
            foreach (var value in data)
            {
                _ = plot.Add.Scatter(value, value);
            }

            AskToCopy(menu, plot);
            copied += await WinUiPlotMenu.CopyToClipboardAsync(plot) ? 1 : 0;
        }

        await Assert.That(samples.Count).IsGreaterThan(0);
        await Assert.That(copied).IsEqualTo(0);
    }

    /// <summary>Checks the menu can be asked to show itself at any place of a control in a window, with items and with none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowContextMenu_IsAcceptedAtAnyPlaceWithAndWithoutItems()
    {
        List<Pixel> places = [];
        var sides = Gen.Float[0, FurthestPixel];
        Gen.Select(sides, sides, static (x, y) => new Pixel(x, y)).Sample(places.Add, iter: Places, threads: 1);
        WinUiPlot control = new();
        var menu = new WinUiPlotMenu(control);
        var asked = 0;
        await TestWindow.Show(control, () =>
        {
            control.Refresh();
            foreach (var place in places)
            {
                menu.Reset();
                menu.ShowContextMenu(place);
                menu.Clear();
                menu.ShowContextMenu(place);
                asked++;
            }
        });

        await Assert.That(asked).IsEqualTo(places.Count);
        await Assert.That(menu.ContextMenuItems.Count).IsEqualTo(0);
    }

    /// <summary>Asks a menu to copy a plot, which it does without making its caller wait.</summary>
    /// <param name="menu">The menu.</param>
    /// <param name="plot">The plot.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void AskToCopy(WinUiPlotMenu menu, PlotModel plot) => menu.CopyToClipboard(plot);

    /// <summary>Gets the labels of the items a new menu has.</summary>
    /// <param name="menu">The menu.</param>
    /// <returns>The labels, in order.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string?[] DefaultLabels(WinUiPlotMenu menu) => Array.ConvertAll(menu.GetDefaultContextMenuItems(), static item => (string?)item.Label);

    /// <summary>Applies one step to a menu and to the labels expected of it.</summary>
    /// <param name="menu">The menu.</param>
    /// <param name="expected">The labels expected, with <see langword="null"/> for a separator.</param>
    /// <param name="step">The step.</param>
    /// <param name="label">The label of an item that is added.</param>
    private static void Apply(WinUiPlotMenu menu, List<string?> expected, int step, string label)
    {
        switch (step)
        {
            case AddItem:
            {
                menu.Add(label, static _ => { });
                expected.Add(label);
                break;
            }

            case AddSeparator:
            {
                menu.AddSeparator();
                expected.Add(null);
                break;
            }

            case ClearItems:
            {
                menu.Clear();
                expected.Clear();
                break;
            }

            default:
            {
                menu.Reset();
                expected.Clear();
                expected.AddRange(DefaultLabels(menu));
                break;
            }
        }
    }

    /// <summary>Tells whether the items of a menu are the ones expected.</summary>
    /// <param name="items">The items.</param>
    /// <param name="expected">The labels expected, with <see langword="null"/> for a separator.</param>
    /// <returns><see langword="true"/> when they match.</returns>
    private static bool Matches(List<ContextMenuItem> items, List<string?> expected)
    {
        if (items.Count != expected.Count)
        {
            return false;
        }

        for (var i = 0; i < items.Count; i++)
        {
            if (items[i].IsSeparator != expected[i] is null || (expected[i] is { } label && items[i].Label != label))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Tells whether a built menu has one entry for each item expected.</summary>
    /// <param name="flyout">The built menu.</param>
    /// <param name="expected">The labels expected, with <see langword="null"/> for a separator.</param>
    /// <returns><see langword="true"/> when they match.</returns>
    private static bool Matches(MenuFlyout flyout, List<string?> expected)
    {
        if (flyout.Items.Count != expected.Count)
        {
            return false;
        }

        for (var i = 0; i < expected.Count; i++)
        {
            var isRight = expected[i] is { } label
                ? flyout.Items[i] is MenuFlyoutItem item && item.Text == label
                : flyout.Items[i] is MenuFlyoutSeparator;
            if (!isRight)
            {
                return false;
            }
        }

        return true;
    }
}
