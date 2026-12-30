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

/// <summary>Properties of <see cref="FontIcon"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class FontIconPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>FontFamily</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontFamily_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FontIcon()),
            Gen.OneOf("Inter", "Arial").Select(static value => new global::Avalonia.Media.FontFamily(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FontFamily = value;
                return EqualityComparer<global::Avalonia.Media.FontFamily>.Default.Equals(
                    target.FontFamily,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(FontIcon.FontFamilyProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(FontIcon.FontFamilyProperty.Name).IsEqualTo(nameof(FontIcon.FontFamily));
    }

    /// <summary>Checks <c>FontSize</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontSize_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FontIcon()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FontSize = value;
                return EqualityComparer<double>.Default.Equals(
                    target.FontSize,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(FontIcon.FontSizeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(FontIcon.FontSizeProperty.Name).IsEqualTo(nameof(FontIcon.FontSize));
    }

    /// <summary>Checks <c>FontStyle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontStyle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FontIcon()),
            Gen.OneOf(Enum.GetValues<global::Avalonia.Media.FontStyle>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FontStyle = value;
                return EqualityComparer<global::Avalonia.Media.FontStyle>.Default.Equals(
                    target.FontStyle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(FontIcon.FontStyleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(FontIcon.FontStyleProperty.Name).IsEqualTo(nameof(FontIcon.FontStyle));
    }

    /// <summary>Checks <c>FontWeight</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontWeight_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FontIcon()),
            Gen.OneOf(Enum.GetValues<global::Avalonia.Media.FontWeight>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FontWeight = value;
                return EqualityComparer<global::Avalonia.Media.FontWeight>.Default.Equals(
                    target.FontWeight,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(FontIcon.FontWeightProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(FontIcon.FontWeightProperty.Name).IsEqualTo(nameof(FontIcon.FontWeight));
    }

    /// <summary>Checks <c>Glyph</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Glyph_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FontIcon()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Glyph = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.Glyph,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(FontIcon.GlyphProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(FontIcon.GlyphProperty.Name).IsEqualTo(nameof(FontIcon.Glyph));
    }
}
