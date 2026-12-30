// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using StackPanel = System.Windows.Controls.StackPanel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>The largest number of stars tried.</summary>
    private const int MostStars = 12;

    /// <summary>Verifies the pointer position maps onto the units of however many stars there are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RatingUnits_StayOnTheScale()
    {
        Gen.Select(Gen.Int[-50, 150], Gen.Int[1, MostStars], Gen.Bool, Drawn.Of).Sample(static (percent, stars, halves) =>
        {
            const int Full = 100;
            var units = RatingControl.RatingUnits(percent, stars, halves);
            var total = stars * (1 + 1);
            var whole = halves || int.IsEvenInteger(units);
            var ends = (percent > 0 || RatingControl.RatingUnits(0, stars, halves) == 0)
                && (percent < Full || units == total);
            return units >= 0 && units <= total && whole && ends;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the panel gets one star for each point, whichever of the two is set first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxRating_SetsTheStarsAndTheScale()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, MostStars], Gen.Int[0, MostStars], Drawn.Of).Sample(
                static input =>
                {
                    var (stars, rating) = input;
                    var control = new RatingControl { Value = rating, MaxRating = stars };
                    FrameworkElementFactory panelFactory = new(typeof(StackPanel)) { Name = "PART_StarsPanel" };
                    control.Template = new(typeof(RatingControl)) { VisualTree = panelFactory };
                    _ = control.ApplyTemplate();
                    var panel = (StackPanel)control.Template.FindName("PART_StarsPanel", control);
                    var expected = Math.Min(rating, stars);
                    if (panel.Children.Count != stars || !DoubleComparison.AreClose(control.Value, expected))
                    {
                        return false;
                    }

                    var filled = 0;
                    foreach (var child in panel.Children)
                    {
                        filled += child is SymbolIcon { Filled: true } ? 1 : 0;
                    }

                    control.MaxRating = stars + 1;
                    return filled == expected && panel.Children.Count == stars + 1
                        && DoubleComparison.AreClose(control.Value, Math.Min(rating, stars + 1));
                },
                iter: 25,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies numbered stars past the maximum are hidden, and there is always at least one star.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxRating_HidesTheSpareNumberedStars()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[-3, MostStars].Sample(
                static stars =>
                {
                    const int Parts = 5;
                    var control = new RatingControl();
                    FrameworkElementFactory root = new(typeof(StackPanel));
                    for (var i = 1; i <= Parts; i++)
                    {
                        root.AppendChild(new(typeof(SymbolIcon)) { Name = $"PART_Star{i}" });
                    }

                    control.Template = new(typeof(RatingControl)) { VisualTree = root };
                    _ = control.ApplyTemplate();
                    control.MaxRating = stars;
                    var shown = 0;
                    for (var i = 1; i <= Parts; i++)
                    {
                        var star = (SymbolIcon)control.Template.FindName($"PART_Star{i}", control);
                        shown += star.Visibility == Visibility.Visible ? 1 : 0;
                    }

                    return control.MaxRating == Math.Max(stars, 1) && shown == Math.Min(control.MaxRating, Parts);
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }
}
