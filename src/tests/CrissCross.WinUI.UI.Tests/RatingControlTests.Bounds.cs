// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using RatingControl = CrissCross.Reactive.WinUI.UI.Controls.RatingControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using RatingControl = CrissCross.WinUI.UI.Controls.RatingControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the limits of a rating, and one without a template.</summary>
public sealed partial class RatingControlTests
{
    /// <summary>The value before the limit changes.</summary>
    private const double Stars = 3D;

    /// <summary>A rating keeps at least one star.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MaxRating_BelowOne_IsOne()
    {
        var rating = new RatingControl { Value = Stars };

        rating.MaxRating = 0;

        await Assert.That($"{rating.MaxRating} {rating.Value}").IsEqualTo("1 1");
    }

    /// <summary>A rating without stars in a template takes pointer positions over its whole area.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Press_WithoutATemplate_MeasuresTheControl()
    {
        var rating = new RatingControl();
        UIElement? measured = null;

        _ = RatingControl.Press(rating, true, 0, (_, area) =>
        {
            measured = area;
            return 0D;
        });

        await Assert.That(measured).IsSameReferenceAs(rating);
    }
}
