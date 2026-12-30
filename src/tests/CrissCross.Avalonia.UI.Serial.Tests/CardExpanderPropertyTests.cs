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

/// <summary>Properties of <see cref="CardExpander"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class CardExpanderPropertyTests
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
            Gen.Const(static () => new CardExpander()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Icon = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Icon,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CardExpander.IconProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CardExpander.IconProperty.Name).IsEqualTo(nameof(CardExpander.Icon));
    }

    /// <summary>Checks <c>CornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CardExpander()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.CornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CardExpander.CornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CardExpander.CornerRadiusProperty.Name).IsEqualTo(nameof(CardExpander.CornerRadius));
    }

    /// <summary>Checks <c>ContentPadding</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentPadding_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CardExpander()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.Thickness(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ContentPadding = value;
                return EqualityComparer<global::Avalonia.Thickness>.Default.Equals(
                    target.ContentPadding,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CardExpander.ContentPaddingProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CardExpander.ContentPaddingProperty.Name).IsEqualTo(nameof(CardExpander.ContentPadding));
    }
}
