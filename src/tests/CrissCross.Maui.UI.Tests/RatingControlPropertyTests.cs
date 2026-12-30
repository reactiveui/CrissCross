// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the rating stays inside its stars.</summary>
public sealed class RatingControlPropertyTests
{
    /// <summary>The number of stars a new control has.</summary>
    private const int DefaultStars = 5;

    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        // A value outside the stars is limited, so only values within the default stars are kept as written.
        var values = Gen.Int[0, DefaultStars];
        var checks = BindablePropertyCheck.Holds(values, RatingControl.ValueProperty, static (RatingControl c) => c.Value, static (c, v) => c.Value = v)
            + BindablePropertyCheck.Holds(Gen.Int[-DefaultStars, DefaultStars], RatingControl.MaxRatingProperty, static (RatingControl c) => c.MaxRating, static (c, v) => c.MaxRating = v)
            + BindablePropertyCheck.Holds(Commands, RatingControl.ValueChangedCommandProperty, static (RatingControl c) => c.ValueChangedCommand, static (c, v) => c.ValueChangedCommand = v)
            + BindablePropertyCheck.Holds(Gen.Bool, RatingControl.IsReadOnlyProperty, static (RatingControl c) => c.IsReadOnly, static (c, v) => c.IsReadOnly = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the value is limited and the stars show it, and only an editable control takes a selection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ratings_StayInsideTheStars()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-2, 8], Gen.Int[-3, 12], Gen.Int[-3, 12], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (stars, value, chosen, readOnly, allowed) = input;
            var command = new RecordingCommand { Allowed = allowed };
            var rating = new RatingControl { Value = value, MaxRating = stars, ValueChangedCommand = command };
            var limit = Math.Max(stars, 1);
            var initial = rating.Value;
            rating.IsReadOnly = readOnly;
            rating.SetRating(chosen);
            var expected = readOnly ? initial : Math.Clamp(chosen, 0, limit);
            var buttons = Find<Button>(rating);
            return rating.MaxRating == stars
                && rating.IsReadOnly == readOnly
                && ReferenceEquals(rating.ValueChangedCommand, command)
                && rating.Value == expected
                && buttons.Count == limit
                && buttons.FindAll(static button => button.Text == "\u2605").Count == expected // filled star
                && command.Executed.Count == (readOnly || !allowed ? 0 : 1)
                && RatingControl.ClampRating(chosen, stars) == Math.Clamp(chosen, 0, limit);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks pressing a star selects it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Star_Pressed_SelectsIt()
    {
        const int ThirdStar = 3;
        var rating = new RatingControl();
        Find<Button>(rating)[ThirdStar - 1].Command.Execute(null);

        await Assert.That(rating.Value).IsEqualTo(ThirdStar);
    }
}
