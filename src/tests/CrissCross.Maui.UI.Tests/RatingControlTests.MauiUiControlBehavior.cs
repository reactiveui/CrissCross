// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.UI.Tests.MauiUiControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>RatingControl</c>.</summary>
public sealed partial class RatingControlTests
{
    /// <summary>Verifies that a rating control clamps input and forwards the selected value through its reactive command boundary.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RatingControl_SetRating_ClampsAndInvokesCommand()
    {
        var command = new CaptureCommand();
        var rating = new RatingControl { MaxRating = MaximumRating, ValueChangedCommand = command };

        rating.SetRating(RequestedRating);

        await Assert.That(rating.Value).IsEqualTo(MaximumRating);
        await Assert.That(rating.Children.Count).IsEqualTo(MaximumRating);
        await Assert.That(command.LastParameter).IsEqualTo(MaximumRating);
    }

    /// <summary>Verifies that the inherited display-only state prevents rating command execution.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RatingControl_ReadOnly_DoesNotChangeSelection()
    {
        var command = new CaptureCommand();
        var rating = new RatingControl { IsReadOnly = true, Value = MaximumRating, ValueChangedCommand = command };

        rating.SetRating(0);

        await Assert.That(rating.Value).IsEqualTo(MaximumRating);
        await Assert.That(command.LastParameter).IsNull();
    }
}
