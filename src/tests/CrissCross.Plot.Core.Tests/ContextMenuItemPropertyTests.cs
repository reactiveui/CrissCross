// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Reporting;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ContextMenuItem</c>.</summary>
public sealed class ContextMenuItemPropertyTests
{
    /// <summary>Checks menu entries, figures and collections of figures keep what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenusAndReports_KeepTheirEntries()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, CatalogueCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (number, separator) = input;
            using var plot = new Plot();
            var invoked = 0;
            ContextMenuItem item = new() { IsSeparator = separator, Label = $"item {number}", OnInvoke = _ => invoked++ };
            item.OnInvoke(plot);
            PlotFigure figure = new(plot, item.Label, "about");
            PlotCollection collection = new();
            collection.Add(plot);
            collection.Add(plot, figure.Title, figure.Description);
            return item.IsSeparator == separator && item.Label == $"item {number}" && invoked == 1 && ReferenceEquals(figure.Plot, plot)
                && collection.Figures.Count == 1 + 1 && collection.Figures[0].Title.Length == 0 && collection.Figures[1].Equals(figure);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
