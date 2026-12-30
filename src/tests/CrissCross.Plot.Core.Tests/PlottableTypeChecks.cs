// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>The rules every type of plottable keeps, however it was added.</summary>
internal static class PlottableTypeChecks
{
    /// <summary>The number of ways, sizes and views drawn for each type.</summary>
    private const int Iterations = 40;

    /// <summary>The smallest picture drawn.</summary>
    private const int Smallest = 200;

    /// <summary>The largest amount added to the picture.</summary>
    private const int Larger = 120;

    /// <summary>The furthest a view starts from the middle.</summary>
    private const int Reach = 20;

    /// <summary>The longest view.</summary>
    private const int Longest = 30;

    /// <summary>A position no view reaches.</summary>
    private const int Far = 100_000;

    /// <summary>What is done with an item before drawing.</summary>
    private enum Kept
    {
        /// <summary>It stays and is shown.</summary>
        Shown = 0,

        /// <summary>It stays and is hidden.</summary>
        Hidden = 1,

        /// <summary>It is taken off the plot.</summary>
        Removed = 2,
    }

    /// <summary>Gets a way of adding an item, a picture size, a view and a legend text.</summary>
    private static Gen<Choice> Choices => Gen.Select(
        Gen.Int[0, int.MaxValue],
        Gen.Int[Smallest, Smallest + Larger],
        Gen.Select(
            Gen.Int[-Reach, Reach],
            Gen.Int[1, Longest],
            Gen.Int[-Reach, Reach],
            Gen.Int[1, Longest],
            static (left, width, bottom, height) => new AxisLimits(left, left + width, bottom, bottom + height)),
        Gen.String[Gen.Char['a', 'z'], 1, 8],
        static (way, size, view, text) => new Choice(way, size, view, text));

    /// <summary>
    /// Checks a shown item changes the picture and is scaled to, a hidden one draws as if it were not there, and the
    /// legend names it only while it is shown.
    /// </summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <returns>The number of choices checked.</returns>
    /// <exception cref="InvalidOperationException">No way in the catalogue adds the type.</exception>
    internal static long Holds<T>()
        where T : class, IPlottable
    {
        var ways = WaysOf(typeof(T));
        if (ways.Length == 0)
        {
            throw new InvalidOperationException($"No way in the catalogue adds {typeof(T).Name}.");
        }

        var count = 0L;
        Choices.Sample(
            choice =>
            {
                _ = Interlocked.Increment(ref count);
                return Broken(ways[choice.Way % ways.Length], in choice).Length == 0;
            },
            iter: Iterations,
            threads: 1,
            print: choice => $"{typeof(T).Name}, way {choice.Way % ways.Length}, breaks '{Broken(ways[choice.Way % ways.Length], in choice)}': {choice}");
        return count;
    }

    /// <summary>Names the first rule one way of adding breaks.</summary>
    /// <param name="way">How to add the item.</param>
    /// <param name="choice">The picture, the view and the legend text.</param>
    /// <returns>The rule, or nothing when every rule holds.</returns>
    private static string Broken(Func<Plot, IPlottable> way, in Choice choice)
    {
        if (!Picture(way, choice.Size, choice.View, Kept.Hidden).AsSpan().SequenceEqual(Picture(way, choice.Size, choice.View, Kept.Removed)))
        {
            return "a hidden item draws as if removed";
        }

        var scaled = BrokenByScaling(way, choice.Size);
        if (scaled.Length > 0)
        {
            return scaled;
        }

        return IsNamed(way, choice.Text) ? string.Empty : "the legend names it only while shown";
    }

    /// <summary>Draws one view of a plot with one item shown, hidden or taken away again.</summary>
    /// <param name="way">How to add the item.</param>
    /// <param name="size">The width and height of the picture.</param>
    /// <param name="view">The view.</param>
    /// <param name="kept">What is done with the item.</param>
    /// <returns>The picture.</returns>
    private static byte[] Picture(Func<Plot, IPlottable> way, int size, in AxisLimits view, Kept kept)
    {
        using var plot = new Plot();

        // Ticks are regenerated only for axes that hold an item, so one far out of view keeps them alike.
        _ = plot.Add.Marker(Far, Far);
        var item = way(plot);
        item.IsVisible = kept == Kept.Shown;

        // An item that manages the view would move it away from the one being compared, shown or not.
        if (item is IManagesAxisLimits manager)
        {
            manager.ManageAxisLimits = false;
        }

        if (kept == Kept.Removed)
        {
            plot.Remove(item);
        }

        plot.Axes.SetLimits(view);
        return plot.GetImage(size, size).GetImageBytes();
    }

    /// <summary>
    /// Checks autoscaling takes in the limits of an item, which hiding it does not change, and that the item then
    /// shows in the picture of that view.
    /// </summary>
    /// <param name="way">How to add the item.</param>
    /// <param name="size">The width and height of the picture.</param>
    /// <returns>The rule it breaks, or nothing.</returns>
    private static string BrokenByScaling(Func<Plot, IPlottable> way, int size)
    {
        using var plot = new Plot();
        var item = way(plot);
        var limits = item.GetAxisLimits();
        plot.Axes.AutoScale();
        var view = plot.Axes.GetLimits(item.Axes.XAxis, item.Axes.YAxis);
        item.IsVisible = false;
        if (!limits.Equals(item.GetAxisLimits()))
        {
            return "hiding does not change the limits";
        }

        if (!PlottableContractCases.Covers(view.Left, view.Right, limits.Left, limits.Right)
            || !PlottableContractCases.Covers(view.Bottom, view.Top, limits.Bottom, limits.Top))
        {
            return "autoscaling takes in the limits";
        }

        // An item that asks for no room leaves the axes unset, so it is looked at in the view of an empty plot.
        var drawn = new AxisLimits(
            limits.XRange.HasBeenSet ? view.Left : AxisLimits.Default.Left,
            limits.XRange.HasBeenSet ? view.Right : AxisLimits.Default.Right,
            limits.YRange.HasBeenSet ? view.Bottom : AxisLimits.Default.Bottom,
            limits.YRange.HasBeenSet ? view.Top : AxisLimits.Default.Top);
        return Picture(way, size, in drawn, Kept.Shown).AsSpan().SequenceEqual(Picture(way, size, in drawn, Kept.Removed))
            ? "a shown item changes the picture"
            : string.Empty;
    }

    /// <summary>Checks an item that takes a legend text is listed in the plot's legend under it while shown.</summary>
    /// <param name="way">How to add the item.</param>
    /// <param name="text">The text.</param>
    /// <returns>Whether it is, or the item takes no text or lists nothing.</returns>
    private static bool IsNamed(Func<Plot, IPlottable> way, string text)
    {
        using var plot = new Plot();
        var item = way(plot);
        if (item is not IHasLegendText legend)
        {
            return true;
        }

        legend.LegendText = text;
        var listsNothing = true;
        foreach (var unused in item.LegendItems)
        {
            listsNothing = false;
        }

        var shown = Lists(plot, text);
        item.IsVisible = false;
        return legend.LegendText == text && (listsNothing || (shown && !Lists(plot, text)));
    }

    /// <summary>Checks whether the legend of a plot has an entry.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="text">The entry's text.</param>
    /// <returns>Whether it has.</returns>
    private static bool Lists(Plot plot, string text)
    {
        foreach (var entry in plot.Legend.GetItems())
        {
            if (entry.LabelText == text)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Gets every way in the catalogue that adds a type.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The ways.</returns>
    private static Func<Plot, IPlottable>[] WaysOf(Type type)
    {
        List<Func<Plot, IPlottable>> found = [];
        foreach (var ways in PlottableCatalogue.Items.Values)
        {
            foreach (var way in ways)
            {
                using var plot = new Plot();
                if (way(plot).GetType() == type)
                {
                    found.Add(way);
                }
            }
        }

        return [.. found];
    }

    /// <summary>A way of adding an item, a picture, a view and a legend text.</summary>
    /// <param name="Way">Which way.</param>
    /// <param name="Size">The width and height of the picture.</param>
    /// <param name="View">The view drawn.</param>
    /// <param name="Text">The legend text.</param>
    private readonly record struct Choice(int Way, int Size, AxisLimits View, string Text);
}
