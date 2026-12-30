// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks rating clamping.</summary>
public sealed partial class RatingControlTests
{
    /// <summary>Verifies an oversized rating is limited to the number of stars.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RatingControl_OversizedValue_IsClamped()
    {
        const int MaxRating = 3;
        const int OversizedRating = 99;
        var rating = new RatingControl { MaxRating = MaxRating, Value = OversizedRating };

        await Assert.That(rating.Value).IsEqualTo(MaxRating);
        await Assert.That(rating.Children.Count).IsEqualTo(MaxRating);
    }

    /// <summary>Verifies a new rating keeps the stars it has, and a new number of stars renames them all.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RatingControl_ChangedValueOrMaximum_UpdatesItsStars()
    {
        const int MaxRating = 3;
        var rating = new RatingControl { MaxRating = MaxRating };
        var first = (Button)rating.Children[0];

        rating.Value = 1;

        await Assert.That(ReferenceEquals(rating.Children[0], first)).IsTrue();
        await Assert.That(first.Text).IsEqualTo("\u2605");

        const int FewerStars = 2;
        rating.MaxRating = FewerStars;

        await Assert.That(rating.Children.Count).IsEqualTo(FewerStars);
        await Assert.That(SemanticProperties.GetDescription(first)).IsEqualTo("1 of 2 stars");

        rating.MaxRating = MaxRating;

        await Assert.That(SemanticProperties.GetDescription((Button)rating.Children[2])).IsEqualTo("3 of 3 stars");
    }
}
