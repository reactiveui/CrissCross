// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using Avalonia.Controls;
using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the plot's context menu.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class AvaPlotMenuPropertyTests
{
    /// <summary>The number of random runs, each of which builds a plot.</summary>
    private const int Iterations = 40;

    /// <summary>The furthest data value tried.</summary>
    private const int Furthest = 1000;

    /// <summary>A limit beyond every data value.</summary>
    private const int Away = 5000;

    /// <summary>The label of a separator in the built menu.</summary>
    private const string Separator = "-";

    /// <summary>A change to a menu.</summary>
    private enum Change
    {
        /// <summary>Add an item.</summary>
        Add = 0,

        /// <summary>Add a separator.</summary>
        Separate = 1,

        /// <summary>Remove every item.</summary>
        Clear = 2,

        /// <summary>Go back to the default items.</summary>
        Reset = 3,
    }

    /// <summary>Verifies added items, separators and clearing match a list, and the built menu shows that list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_FollowTheChanges() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<Change>(), Gen.String, Drawn.Of).Array.Sample(
            static changes =>
            {
                var plot = new AvaPlot();
                var menu = new AvaPlotMenu(plot);
                var defaults = Labels(menu.GetDefaultContextMenuItems());
                List<string> model = [.. defaults];
                foreach (var (change, label) in changes)
                {
                    Apply(menu, model, defaults, change, label);
                }

                var built = (List<MenuItem>)menu.GetContextMenu(plot.Plot).ItemsSource!;
                var same = built.Count == model.Count && menu.ContextMenuItems.Count == model.Count;
                for (var i = 0; same && i < model.Count; i++)
                {
                    same = string.Equals((string?)built[i].Header, model[i], StringComparison.Ordinal);
                }

                return QueuedWork.Run(same);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies autoscale fits any data, the file name is kept, and copying without a window does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Actions_WorkOnAnyPlot() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-Furthest, Furthest].Array[2, Iterations], Gen.String, Drawn.Of).Sample(
            static (values, name) =>
            {
                var control = new AvaPlot();
                var menu = new AvaPlotMenu(control) { DefaultSaveImageFilename = name };
                _ = control.Plot.Add.Signal(values);
                control.Plot.Axes.SetLimits(Away, Away + Furthest, Away, Away + Furthest);
                menu.Autoscale(control.Plot);
                menu.CopyToClipboard(control.Plot);
                var limits = control.Plot.Axes.GetLimits();
                var fits = limits.Left <= 0 && limits.Right >= values.Length - 1;
                foreach (var value in values)
                {
                    fits &= value >= limits.Bottom && value <= limits.Top;
                }

                return QueuedWork.Run(fits && string.Equals(menu.DefaultSaveImageFilename, name, StringComparison.Ordinal));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Makes one change to the menu and the same change to the list.</summary>
    /// <param name="menu">The menu.</param>
    /// <param name="model">The labels expected.</param>
    /// <param name="defaults">The labels of a new menu.</param>
    /// <param name="change">Which change to make.</param>
    /// <param name="label">The label of an added item.</param>
    private static void Apply(AvaPlotMenu menu, List<string> model, List<string> defaults, Change change, string label)
    {
        if (change == Change.Add)
        {
            menu.Add(label, static _ => { });
            model.Add(label);
        }
        else if (change == Change.Separate)
        {
            menu.AddSeparator();
            model.Add(Separator);
        }
        else if (change == Change.Clear)
        {
            menu.Clear();
            model.Clear();
        }
        else
        {
            menu.Reset();
            model.Clear();
            model.AddRange(CollectionsMarshal.AsSpan(defaults));
        }
    }

    /// <summary>Reads the labels of some items.</summary>
    /// <param name="items">The items.</param>
    /// <returns>The labels.</returns>
    private static List<string> Labels(global::CrissCross.Plot.ContextMenuItem[] items)
    {
        List<string> labels = [];
        foreach (var item in items)
        {
            labels.Add(item.Label);
        }

        return labels;
    }
}
