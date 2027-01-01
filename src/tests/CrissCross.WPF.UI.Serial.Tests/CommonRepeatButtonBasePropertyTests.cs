// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Mouse = System.Windows.Input.Mouse;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>CommonRepeatButtonBase</c>.</summary>
public sealed class CommonRepeatButtonBasePropertyTests
{
    /// <summary>Verifies the defaults of a new button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_SetsTheDefaults()
    {
        const double Outer = 3D;
        const double Inner = 2D;
        var button = new ExposedCommonRepeatButton();
        await Assert.That(button.CornerRadius1 == new CornerRadius(Outer)
            && button.CornerRadius2 == new CornerRadius(Inner)
            && button.FocusBorderThickness == new Thickness(Inner)
            && ReferenceEquals(button.FocusBrush, Brushes.Orange)
            && button.GlareBrush is null
            && button.MinorBorderBrush1 is LinearGradientBrush
            && button.MinorBorderThickness1 == new Thickness(0)).IsTrue();
    }

    /// <summary>Verifies only a known button name finds a style, and the constructor leaves styling to the theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlStyle_FindsOnlyKnownButtons()
    {
        Gen.Int[0, 1000].Sample(
            static number => ExposedCommonRepeatButton.ExposedControlStyle($"Missing{number}") is null,
            iter: 10,
            threads: 1);
        await Assert.That(ExposedCommonRepeatButton.ExposedControlStyle(typeof(BezelRepeatButton).FullName!)?.TargetType == typeof(BezelRepeatButton)
            && new ExposedCommonRepeatButton().ReadLocalValue(FrameworkElement.StyleProperty) == DependencyProperty.UnsetValue).IsTrue();
    }

    /// <summary>Verifies the outer corner radius keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedCommonRepeatButton(),
            CommonRepeatButtonBase.CornerRadius1Property,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius1 = value,
            static owner => owner.CornerRadius1)).IsTrue();

    /// <summary>Verifies the inner corner radius keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius2_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedCommonRepeatButton(),
            CommonRepeatButtonBase.CornerRadius2Property,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius2 = value,
            static owner => owner.CornerRadius2)).IsTrue();

    /// <summary>Verifies the focus border thickness keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBorderThickness_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedCommonRepeatButton(),
            CommonRepeatButtonBase.FocusBorderThicknessProperty,
            UiValues.Margin,
            static (owner, value) => owner.FocusBorderThickness = value,
            static owner => owner.FocusBorderThickness)).IsTrue();

    /// <summary>Verifies the focus brush keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedCommonRepeatButton(),
            CommonRepeatButtonBase.FocusBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.FocusBrush = value,
            static owner => owner.FocusBrush)).IsTrue();

    /// <summary>Verifies the glare brush keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedCommonRepeatButton(),
            CommonRepeatButtonBase.GlareBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.GlareBrush = value,
            static owner => owner.GlareBrush)).IsTrue();

    /// <summary>Verifies the minor border brush keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderBrush1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedCommonRepeatButton(),
            CommonRepeatButtonBase.MinorBorderBrush1Property,
            UiValues.Paint,
            static (owner, value) => owner.MinorBorderBrush1 = value,
            static owner => owner.MinorBorderBrush1)).IsTrue();

    /// <summary>Verifies the minor border thickness keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderThickness1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedCommonRepeatButton(),
            CommonRepeatButtonBase.MinorBorderThickness1Property,
            UiValues.Margin,
            static (owner, value) => owner.MinorBorderThickness1 = value,
            static owner => owner.MinorBorderThickness1)).IsTrue();

    /// <summary>Verifies the indicator shows while the pointer is over the button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnMouseEnterAndOnMouseLeave_ShowTheIndicatorOnlyWhileThePointerIsOver() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ExposedCommonRepeatButton(),
            UiValues.Margin,
            static (button, thickness) =>
            {
                var hint = ButtonHint.Attach(button);
                button.FocusBorderThickness = thickness;
                button.ExposedOnMouseEnter(ButtonHint.Mouse(Mouse.MouseEnterEvent));
                var hovered = hint.BorderThickness == thickness;
                button.ExposedOnMouseLeave(ButtonHint.Mouse(Mouse.MouseLeaveEvent));
                var left = hint.BorderThickness == new Thickness(0);
                button.ExposedOnMouseEnter(ButtonHint.Mouse(Mouse.MouseEnterEvent));
                button.ExposedOnLostFocus();
                var lost = hint.BorderThickness == new Thickness(0);
                return hovered && left && lost;
            })).IsTrue();

    /// <summary>Verifies the style is never written out and a corner radius that was set always is, whatever the radius.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShouldSerializeProperty_LeavesOutOnlyTheStyle() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ExposedCommonRepeatButton(),
            UiValues.Corners,
            static (button, radius) =>
            {
                button.CornerRadius1 = radius;
                return !button.ExposedShouldSerialize(FrameworkElement.StyleProperty)
                    && button.ExposedShouldSerialize(CommonRepeatButtonBase.CornerRadius1Property);
            })).IsTrue();

    /// <summary>Verifies a button without a template ignores the pointer, and its style is never written out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithoutATemplate_ThePointerIsIgnored()
    {
        var button = new ExposedCommonRepeatButton { Template = null };
        button.ExposedOnMouseEnter(ButtonHint.Mouse(Mouse.MouseEnterEvent));
        button.ExposedOnMouseLeave(ButtonHint.Mouse(Mouse.MouseLeaveEvent));
        button.IsEnabled = false;
        button.CornerRadius1 = new(1);
        await Assert.That(!button.ExposedShouldSerialize(FrameworkElement.StyleProperty)
            && button.ExposedShouldSerialize(CommonRepeatButtonBase.CornerRadius1Property)).IsTrue();
    }
}
