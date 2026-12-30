// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that every setting of a legend changes what it draws or lists.</summary>
internal static class LegendCases
{
    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 260;

    /// <summary>A large number of pixels, big enough to see.</summary>
    internal const int Wide = 14;

    /// <summary>The number of entries added by hand.</summary>
    internal const int Entries = 3;

    /// <summary>The place in <see cref="Changes"/> of the change to the monospace font.</summary>
    private const int MonospaceChange = 10;

    /// <summary>Backs <see cref="Changes"/>.</summary>
    private static readonly Action<Legend>[] _changes = [
        static legend => legend.Alignment = Alignment.UpperLeft,
        static legend => legend.Alignment = Alignment.UpperCenter,
        static legend => legend.Orientation = Orientation.Horizontal,
        static legend => legend.Margin = new(Wide + Wide),
        static legend => legend.Padding = new(Wide),
        static legend => legend.SymbolWidth = Wide + Wide + Wide,
        static legend => legend.SymbolHeight = Wide + Wide,
        static legend => legend.SymbolPadding = Wide + Wide,
        static legend => legend.InterItemPadding = new(Wide),
        static legend => legend.FontSize = Wide + Wide,
        static legend => legend.FontName = Fonts.Monospace,
        static legend => legend.FontColor = Colors.Red,
        static legend => legend.OutlineStyle = new() { Width = Wide, Color = Colors.Green },
        static legend => legend.OutlineWidth = Wide,
        static legend => legend.OutlineColor = Colors.Red,
        static legend =>
        {
            legend.OutlineWidth = Entries;
            legend.OutlinePattern = LinePattern.Dotted;
        },
        static legend => legend.BackgroundFillStyle.Color = Colors.Red,
        static legend => legend.BackgroundColor = Colors.Blue,
        static legend =>
        {
            legend.BackgroundHatch = new Hatches.Striped();
            legend.BackgroundHatchColor = Colors.Red;
        },
        static legend => legend.ShadowFillStyle.Color = Colors.Red,
        static legend => legend.ShadowOffset = new(Wide, Wide),
        static legend => legend.MarkerShapeOverride = MarkerShape.FilledSquare,
        static legend => legend.DisplayPlottableLegendItems = false,
        static legend => legend.ShowItemsFromHiddenPlottables = true,
        static legend =>
        {
            legend.ShowItemsFromHiddenPlottables = true;
            legend.HiddenItemOpacity = 1;
        },
    ];

    /// <summary>Gets each setting of a legend, as a change from how it starts.</summary>
    internal static Action<Legend>[] Changes => [.. _changes];

    /// <summary>Gets the fonts this machine draws ordinary and monospace text with, for a failed check to say.</summary>
    internal static string FontsInUse =>
        $"default '{Fonts.GetTypeface(Fonts.Default, false, false).FamilyName}', monospace '{Fonts.GetTypeface(Fonts.Monospace, false, false).FamilyName}'";

    /// <summary>
    /// Gets a value indicating whether this machine draws monospace text with a font of its own. A machine with none of the
    /// monospace fonts draws it with the default font, so there the change to the monospace font cannot show.
    /// </summary>
    private static bool HasItsOwnMonospaceFont =>
        Fonts.GetTypeface(Fonts.Monospace, false, false).FamilyName != Fonts.GetTypeface(Fonts.Default, false, false).FamilyName;

    /// <summary>Draws a legend before and after a change.</summary>
    /// <param name="which">The change.</param>
    /// <param name="size">The width and height.</param>
    /// <returns>Whether the pictures differ.</returns>
    internal static bool Shows(int which, int size)
    {
        if (which == MonospaceChange && !HasItsOwnMonospaceFont)
        {
            return true;
        }

        using var plot = new Plot();
        plot.Add.Marker(0, 0).LegendText = "shown";
        var hidden = plot.Add.Marker(1, 1);
        hidden.LegendText = "hidden entry";
        hidden.IsVisible = false;
        for (var index = 0; index < Entries; index++)
        {
            plot.Legend.ManualItems.Add(new() { LabelText = "manual", LineWidth = 1, LineColor = Colors.Black, MarkerShape = MarkerShape.FilledCircle, MarkerSize = Wide });
        }

        plot.Legend.IsVisible = true;
        if (which == Changes.Length - 1)
        {
            plot.Legend.ShowItemsFromHiddenPlottables = true;
        }

        var before = plot.GetImage(size, size).GetImageBytes();
        Changes[which](plot.Legend);
        return !plot.GetImage(size, size).GetImageBytes().AsSpan().SequenceEqual(before);
    }
}
