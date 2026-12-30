// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI.Controls;
#endif
using Control = System.Windows.Controls.Control;
using ControlTemplate = System.Windows.Controls.ControlTemplate;
using Grid = System.Windows.Controls.Grid;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>How far apart two readings may be and still be the same.</summary>
    private const double ToleranceForTemplatePart = 1E-9;

    /// <summary>The number of stars.</summary>
    private const int StarsForTemplatePart = 3;

    /// <summary>The rating given.</summary>
    private const double Rated = 2;

    /// <summary>Verifies the rating takes a value without its stars.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RatingControl_CarriesOnWithoutParts()
    {
        RatingControl rating = new();
        ApplyBare(rating);
        rating.MaxRating = StarsForTemplatePart;
        rating.Value = Rated;
        await Assert.That(Math.Abs(rating.Value - Rated) < ToleranceForTemplatePart).IsTrue();
    }

    /// <summary>Gives a control a template with no named parts.</summary>
    /// <param name="control">The control.</param>
    private static void ApplyBare(Control control)
    {
        control.Template = new(control.GetType()) { VisualTree = new(typeof(Grid)) };
        _ = control.ApplyTemplate();
        control.OnApplyTemplate();
    }
}
