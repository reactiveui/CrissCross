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

/// <summary>Properties of <see cref="TextBlock"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class TextBlockPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>FontTypography</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontTypography_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TextBlock()),
            Gen.OneOf(Enum.GetValues<FontTypography>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FontTypography = value;
                return EqualityComparer<FontTypography>.Default.Equals(
                    target.FontTypography,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TextBlock.FontTypographyProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TextBlock.FontTypographyProperty.Name).IsEqualTo(nameof(TextBlock.FontTypography));
    }

    /// <summary>Checks <c>Appearance</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TextBlock()),
            Gen.OneOf(Enum.GetValues<TextColor>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Appearance = value;
                return EqualityComparer<TextColor>.Default.Equals(
                    target.Appearance,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TextBlock.AppearanceProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TextBlock.AppearanceProperty.Name).IsEqualTo(nameof(TextBlock.Appearance));
    }
}
