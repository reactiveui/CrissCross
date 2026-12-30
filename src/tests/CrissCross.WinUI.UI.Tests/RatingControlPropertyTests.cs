// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using RatingControl = CrissCross.Reactive.WinUI.UI.Controls.RatingControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using RatingControl = CrissCross.WinUI.UI.Controls.RatingControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="RatingControl"/>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>The smallest number of stars that is generated. Ratings are up to it.</summary>
    private const int FewestStars = 5;

    /// <summary>The largest number of stars that is generated.</summary>
    private const int MostStars = 20;

    /// <summary>The digits after which two ratings are the same, as the control compares them with a tolerance.</summary>
    private const int RatingDigits = 6;

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new RatingControl(),
                SettingCheck.Of<RatingControl, double>(
                    nameof(RatingControl.Value),
                    ValidValues.Between(0D, FewestStars),
                    static (owner, value) => owner.Value = value,
                    static owner => owner.Value),
                SettingCheck.Of<RatingControl, double>(
                    nameof(RatingControl.Value),
                    ValidValues.Between(0D, FewestStars),
                    static (owner, value) => owner.SetValue(RatingControl.ValueProperty, value),
                    static owner => owner.Value),
                SettingCheck.Of<RatingControl, int>(
                    nameof(RatingControl.MaxRating),
                    ValidValues.Between(FewestStars, MostStars),
                    static (owner, value) => owner.MaxRating = value,
                    static owner => owner.MaxRating),
                SettingCheck.Of<RatingControl, int>(
                    nameof(RatingControl.MaxRating),
                    ValidValues.Between(FewestStars, MostStars),
                    static (owner, value) => owner.SetValue(RatingControl.MaxRatingProperty, value),
                    static owner => owner.MaxRating),
                SettingCheck.Of<RatingControl, bool>(
                    nameof(RatingControl.HalfStarEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.HalfStarEnabled = value,
                    static owner => owner.HalfStarEnabled),
                SettingCheck.Of<RatingControl, bool>(
                    nameof(RatingControl.HalfStarEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(RatingControl.HalfStarEnabledProperty, value),
                    static owner => owner.HalfStarEnabled)) > 0)).IsTrue();

    /// <summary>A rating outside the stars is brought to the nearest end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_IsKeptWithinTheStars() =>
        await Assert.That((SettingCheck.Clamps(
                static () => new RatingControl { MaxRating = FewestStars },
                ValidValues.Number,
                static (owner, value) => owner.Value = value,
                static owner => Math.Round(owner.Value, RatingDigits),
                static value => Math.Round(Math.Clamp(value, 0D, FewestStars), RatingDigits)) > 0)).IsTrue();
}
