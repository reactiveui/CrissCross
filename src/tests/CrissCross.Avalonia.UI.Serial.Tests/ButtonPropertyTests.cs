// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="Button"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ButtonPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>Icon</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Button()),
            Gen.Const(static () => (object)new SymbolIcon()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Icon = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Icon,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Button.IconProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Button.IconProperty.Name).IsEqualTo(nameof(Button.Icon));
    }

    /// <summary>Checks <c>Appearance</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Button()),
            Gen.OneOf(Enum.GetValues<ControlAppearance>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Appearance = value;
                return EqualityComparer<ControlAppearance>.Default.Equals(
                    target.Appearance,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Button.AppearanceProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Button.AppearanceProperty.Name).IsEqualTo(nameof(Button.Appearance));
    }

    /// <summary>Checks <c>MouseOverBackground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBackground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Button()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.MouseOverBackground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.MouseOverBackground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Button.MouseOverBackgroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Button.MouseOverBackgroundProperty.Name).IsEqualTo(nameof(Button.MouseOverBackground));
    }

    /// <summary>Checks <c>MouseOverBorderBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBorderBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Button()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.MouseOverBorderBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.MouseOverBorderBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Button.MouseOverBorderBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Button.MouseOverBorderBrushProperty.Name).IsEqualTo(nameof(Button.MouseOverBorderBrush));
    }

    /// <summary>Checks <c>MouseOverForeground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverForeground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Button()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.MouseOverForeground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.MouseOverForeground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Button.MouseOverForegroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Button.MouseOverForegroundProperty.Name).IsEqualTo(nameof(Button.MouseOverForeground));
    }

    /// <summary>Checks <c>PressedForeground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedForeground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Button()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PressedForeground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.PressedForeground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Button.PressedForegroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Button.PressedForegroundProperty.Name).IsEqualTo(nameof(Button.PressedForeground));
    }

    /// <summary>Checks <c>PressedBackground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBackground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Button()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PressedBackground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.PressedBackground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Button.PressedBackgroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Button.PressedBackgroundProperty.Name).IsEqualTo(nameof(Button.PressedBackground));
    }

    /// <summary>Checks <c>PressedBorderBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBorderBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Button()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PressedBorderBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.PressedBorderBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Button.PressedBorderBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Button.PressedBorderBrushProperty.Name).IsEqualTo(nameof(Button.PressedBorderBrush));
    }

    /// <summary>Checks <c>CornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Button()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.CornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Button.CornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Button.CornerRadiusProperty.Name).IsEqualTo(nameof(Button.CornerRadius));
    }

    /// <summary>Checks a shown button with no icon draws its content in the middle, with no room kept for an icon.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonWithoutAnIcon_KeepsNoRoomForOne()
    {
        Gen.String[Gen.Char['a', 'z'], 1, Samples].Sample(
            static text =>
            {
                var bare = new Button { Content = text };
                var iconed = new Button { Content = text, Icon = new SymbolIcon() };
                using var host = new ControlHost(new global::Avalonia.Controls.StackPanel { Children = { bare, iconed } });
                var content = Part(bare, "PART_ContentPresenter");
                var border = Part(bare, "RootBorder");
                var left = global::Avalonia.VisualExtensions.TranslatePoint(content, default, border)!.Value.X;
                var right = border.Bounds.Width - left - content.Bounds.Width;

                return Math.Abs(left - right) <= 1 && bare.DesiredSize.Width < iconed.DesiredSize.Width;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new Button().Icon).IsNull();
    }

    /// <summary>Finds a named part of a shown button.</summary>
    /// <param name="button">The button.</param>
    /// <param name="name">The name.</param>
    /// <returns>The part.</returns>
    private static global::Avalonia.Controls.Control Part(Button button, string name)
    {
        foreach (var visual in global::Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(button))
        {
            if (visual is global::Avalonia.Controls.Control control && control.Name == name)
            {
                return control;
            }
        }

        return button;
    }
}
