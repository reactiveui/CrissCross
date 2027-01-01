// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCrossSymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;
using RatingControl = CrissCross.Reactive.WinUI.UI.Controls.RatingControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCrossSymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;
using RatingControl = CrissCross.WinUI.UI.Controls.RatingControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the stars and the states of a shown rating.</summary>
public sealed partial class RatingControlTests
{
    /// <summary>A rating scale longer than the default.</summary>
    private const int More = 8;

    /// <summary>A rating scale shorter than the default.</summary>
    private const int Fewer = 3;

    /// <summary>The template gains and loses stars with the largest rating.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxRating_AddsAndHidesStars()
    {
        var control = new RatingControl();
        var seen = string.Empty;

        await TestWindow.Show(control, () =>
        {
            var stars = TestWindow.Find<Microsoft.UI.Xaml.Controls.Panel>(control, "StarsContainer")!;
            var first = VisibleChildren(stars);
            control.MaxRating = More;
            var more = VisibleChildren(stars);
            control.MaxRating = Fewer;
            seen = $"{first} {more} {VisibleChildren(stars)}";
        });

        await Assert.That(seen).IsEqualTo("5 8 3");
    }

    /// <summary>A rating between two whole stars shows a half star, and a whole rating shows none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_BetweenStars_ShowsAHalfStar()
    {
        const double Between = 2.5D;
        var control = new RatingControl();
        var seen = string.Empty;

        await TestWindow.Show(control, () =>
        {
            var star = TestWindow.Find<CrissCrossSymbolIcon>(control, "PART_Star3")!;
            control.Value = Between;
            var between = star.Symbol;
            control.Value = Fewer;
            seen = $"{between} {star.Symbol}";
        });

        await Assert.That(seen).IsEqualTo("StarHalf28 Star28");
    }

    /// <summary>Disabling the control takes the disabled state of the template, and enabling it the normal one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsEnabled_PicksTheTemplateState()
    {
        var control = new RatingControl();
        var seen = string.Empty;

        await TestWindow.Show(control, async () =>
        {
            var root = (FrameworkElement)VisualTreeHelper.GetChild(control, 0);
            var enabled = CommonState(root);

            // WinUI reports a change of IsEnabled after the code that made it has returned.
            control.IsEnabled = false;
            _ = await TestWindow.WaitUntil(() => CommonState(root) == "Disabled");
            var disabled = CommonState(root);
            control.IsEnabled = true;
            _ = await TestWindow.WaitUntil(() => CommonState(root) == "Normal");
            seen = $"{enabled} {disabled} {CommonState(root)}";
        });

        await Assert.That(seen).IsEqualTo("Normal Disabled Normal");
    }

    /// <summary>Counts the visible children of a panel.</summary>
    /// <param name="panel">The panel.</param>
    /// <returns>The number of visible children.</returns>
    private static int VisibleChildren(Microsoft.UI.Xaml.Controls.Panel panel)
    {
        var count = 0;
        foreach (var child in panel.Children)
        {
            count += child.Visibility == Visibility.Visible ? 1 : 0;
        }

        return count;
    }

    /// <summary>Reads the common state of a template.</summary>
    /// <param name="root">The root of the template.</param>
    /// <returns>The state.</returns>
    private static string CommonState(FrameworkElement root)
    {
        foreach (var group in VisualStateManager.GetVisualStateGroups(root))
        {
            if (string.Equals(group.Name, "CommonStates", StringComparison.Ordinal))
            {
                return group.CurrentState?.Name ?? string.Empty;
            }
        }

        return string.Empty;
    }
}
