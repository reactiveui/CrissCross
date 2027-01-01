// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.System;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="RatingControl"/>.</summary>
public sealed partial class RatingControlTests
{
    /// <summary>A position selects half stars, or whole stars when half stars are off.</summary>
    /// <param name="percentage">The position.</param>
    /// <param name="starCount">The number of stars.</param>
    /// <param name="isHalfStarEnabled">Whether half stars can be selected.</param>
    /// <param name="expected">The expected number of half stars.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 5, true, 0)]
    [Arguments(1D, 5, true, 0)]
    [Arguments(3D, 5, true, 1)]
    [Arguments(10D, 5, true, 1)]
    [Arguments(15D, 5, true, 2)]
    [Arguments(100D, 5, true, 10)]
    [Arguments(150D, 5, true, 10)]
    [Arguments(-20D, 5, true, 0)]
    [Arguments(10D, 5, false, 0)]
    [Arguments(20D, 5, false, 2)]
    [Arguments(25D, 5, false, 4)]
    [Arguments(100D, 5, false, 10)]
    [Arguments(100D, 3, false, 6)]
    [Arguments(50D, 10, true, 10)]
    public async Task GetUnits_FitsThePosition(double percentage, int starCount, bool isHalfStarEnabled, int expected) =>
        await Assert.That(RatingControl.GetUnits(percentage, starCount, isHalfStarEnabled)).IsEqualTo(expected);

    /// <summary>A star is empty, half or full.</summary>
    /// <param name="index">The position of the star.</param>
    /// <param name="units">The rating in half stars.</param>
    /// <param name="symbol">The expected symbol.</param>
    /// <param name="isFilled">Whether the star is filled.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 0, SymbolRegular.Star28, false)]
    [Arguments(0, 1, SymbolRegular.StarHalf28, false)]
    [Arguments(0, 2, SymbolRegular.Star28, true)]
    [Arguments(2, 4, SymbolRegular.Star28, false)]
    [Arguments(2, 5, SymbolRegular.StarHalf28, false)]
    [Arguments(2, 10, SymbolRegular.Star28, true)]
    public async Task GetStar_FitsTheRating(int index, int units, SymbolRegular symbol, bool isFilled) =>
        await Assert.That(RatingControl.GetStar(index, units)).IsEqualTo(new(symbol, isFilled));

    /// <summary>A position and an arrow key change the rating, and more stars than the template has can be shown.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Rating_FollowsPositionsAndArrows()
    {
        const double halfStep = 0.25D;
        const int manyStars = 7;
        var seen = string.Empty;
        var rating = new RatingControl();
        var changes = 0;
        rating.ValueChanged += (_, _) => changes++;
        await TestWindow.Show(rating, async () =>
        {
            _ = await TestWindow.WaitUntil(() => rating.ActualWidth > 0D);
            rating.MaxRating = manyStars;
            rating.UpdateLayout();
            rating.Value = manyStars + 1;
            var limited = rating.Value;
            rating.HalfStarEnabled = false;
            var whole = rating.Value;
            rating.Value = double.NaN;
            var cleared = Math.Abs(rating.Value) < halfStep;
            rating.Content = "rate";
            rating.IsEnabled = false;
            rating.Template = (Microsoft.UI.Xaml.Controls.ControlTemplate)Microsoft.UI.Xaml.Markup.XamlReader.Load(
                "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Grid /></ControlTemplate>");
            _ = rating.ApplyTemplate();
            rating.UpdateLayout();
            seen = $"{limited} {whole} {cleared} {changes > 0}";
        });

        await Assert.That(seen).IsEqualTo("7 7 True True");
    }

    /// <summary>A position across the stars and an arrow key give their rating units and steps.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Rating_DecisionsFollowTheirInputs()
    {
        const int stars = 5;
        const double width = 100D;
        var units = $"{RatingControl.GetUnitsAt(width, width, stars, true)} {RatingControl.GetUnitsAt(width, 0D, stars, true)}";
        var steps = string.Join(
            "/",
            RatingControl.GetKeyStep(VirtualKey.Right, true),
            RatingControl.GetKeyStep(VirtualKey.Up, false),
            RatingControl.GetKeyStep(VirtualKey.Left, false),
            RatingControl.GetKeyStep(VirtualKey.Down, true),
            RatingControl.GetKeyStep(VirtualKey.Tab, true));

        await Assert.That($"{units}|{steps}").IsEqualTo("10 0|0.5/1/-1/-0.5/0");
    }

    /// <summary>The pointer previews a rating, leaving restores it, a press commits it, and arrows step it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PointerAndKeys_PreviewCommitAndStepTheRating()
    {
        var seen = string.Empty;
        var rating = new RatingControl { HalfStarEnabled = false };
        await TestWindow.Show(rating, async () =>
        {
            _ = await TestWindow.WaitUntil(() => rating.ActualWidth > 0D);
            var star = TestWindow.Find<SymbolIcon>(rating, "PART_Star1")!;
            static double End(int inset, Microsoft.UI.Xaml.UIElement area) => ((Microsoft.UI.Xaml.FrameworkElement)area).ActualWidth - inset;

            RatingControl.Hover(rating, true, 0, End);
            var held = star.Filled;
            RatingControl.Hover(rating, false, 0, End);
            var previewed = $"{star.Filled} {rating.Value}";
            RatingControl.Leave(rating);
            var left = star.Filled;
            var refused = RatingControl.Press(rating, false, 0, End);
            var pressed = RatingControl.Press(rating, true, 0, End);
            var committed = rating.Value;
            var stepped = RatingControl.HandleKey(rating, VirtualKey.Left);
            var ignored = RatingControl.HandleKey(rating, VirtualKey.Tab);
            seen = $"{held} {previewed} {left}|{refused} {pressed} {committed}|{stepped} {ignored} {rating.Value}";
        });

        await Assert.That(seen).IsEqualTo("False True 0 False|False True 5|True False 4");
    }
}
