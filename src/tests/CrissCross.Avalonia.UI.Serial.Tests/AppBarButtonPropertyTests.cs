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

/// <summary>Properties of <see cref="AppBarButton"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class AppBarButtonPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>BackgroundGlyph</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackgroundGlyph_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.BackgroundGlyph = value;
                return EqualityComparer<string>.Default.Equals(
                    target.BackgroundGlyph,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.BackgroundGlyphProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.BackgroundGlyphProperty.Name).IsEqualTo(nameof(AppBarButton.BackgroundGlyph));
    }

    /// <summary>Checks <c>BackgroundGlyphFontSize</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackgroundGlyphFontSize_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.BackgroundGlyphFontSize = value;
                return EqualityComparer<double>.Default.Equals(
                    target.BackgroundGlyphFontSize,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.BackgroundGlyphFontSizeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.BackgroundGlyphFontSizeProperty.Name).IsEqualTo(nameof(AppBarButton.BackgroundGlyphFontSize));
    }

    /// <summary>Checks <c>ElipseDiameter</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ElipseDiameter_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ElipseDiameter = value;
                return EqualityComparer<double>.Default.Equals(
                    target.ElipseDiameter,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.ElipseDiameterProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.ElipseDiameterProperty.Name).IsEqualTo(nameof(AppBarButton.ElipseDiameter));
    }

    /// <summary>Checks <c>ForegroundGlyph</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForegroundGlyph_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ForegroundGlyph = value;
                return EqualityComparer<string>.Default.Equals(
                    target.ForegroundGlyph,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.ForegroundGlyphProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.ForegroundGlyphProperty.Name).IsEqualTo(nameof(AppBarButton.ForegroundGlyph));
    }

    /// <summary>Checks <c>ForegroundGlyphColor</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForegroundGlyphColor_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ForegroundGlyphColor = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.ForegroundGlyphColor,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.ForegroundGlyphColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.ForegroundGlyphColorProperty.Name).IsEqualTo(nameof(AppBarButton.ForegroundGlyphColor));
    }

    /// <summary>Checks <c>ForegroundGlyphFontSize</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForegroundGlyphFontSize_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ForegroundGlyphFontSize = value;
                return EqualityComparer<double>.Default.Equals(
                    target.ForegroundGlyphFontSize,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.ForegroundGlyphFontSizeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.ForegroundGlyphFontSizeProperty.Name).IsEqualTo(nameof(AppBarButton.ForegroundGlyphFontSize));
    }

    /// <summary>Checks <c>Icon</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.OneOf(Enum.GetValues<SymbolRegular>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Icon = value;
                return EqualityComparer<SymbolRegular>.Default.Equals(
                    target.Icon,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.IconProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.IconProperty.Name).IsEqualTo(nameof(AppBarButton.Icon));
    }

    /// <summary>Checks <c>IconData</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconData_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.Int[1, Largest].Select(static value => (global::Avalonia.Media.Geometry)new global::Avalonia.Media.RectangleGeometry(new(0, 0, value, value))),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IconData = value;
                return EqualityComparer<global::Avalonia.Media.Geometry?>.Default.Equals(
                    target.IconData,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.IconDataProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.IconDataProperty.Name).IsEqualTo(nameof(AppBarButton.IconData));
    }

    /// <summary>Checks <c>IconHeight</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconHeight_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IconHeight = value;
                return EqualityComparer<double>.Default.Equals(
                    target.IconHeight,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.IconHeightProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.IconHeightProperty.Name).IsEqualTo(nameof(AppBarButton.IconHeight));
    }

    /// <summary>Checks <c>IconWidth</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconWidth_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IconWidth = value;
                return EqualityComparer<double>.Default.Equals(
                    target.IconWidth,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.IconWidthProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.IconWidthProperty.Name).IsEqualTo(nameof(AppBarButton.IconWidth));
    }

    /// <summary>Checks <c>IsIconFilled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsIconFilled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBarButton()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsIconFilled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsIconFilled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBarButton.IsIconFilledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBarButton.IsIconFilledProperty.Name).IsEqualTo(nameof(AppBarButton.IsIconFilled));
    }
}
