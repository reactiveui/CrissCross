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

/// <summary>Properties of <see cref="InfoBadge"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class InfoBadgePropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>Severity</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new InfoBadge()),
            Gen.OneOf(Enum.GetValues<InfoBadgeSeverity>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Severity = value;
                return EqualityComparer<InfoBadgeSeverity>.Default.Equals(
                    target.Severity,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(InfoBadge.SeverityProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(InfoBadge.SeverityProperty.Name).IsEqualTo(nameof(InfoBadge.Severity));
    }

    /// <summary>Checks <c>Value</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new InfoBadge()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Value = value;
                return EqualityComparer<string>.Default.Equals(
                    target.Value,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(InfoBadge.ValueProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(InfoBadge.ValueProperty.Name).IsEqualTo(nameof(InfoBadge.Value));
    }

    /// <summary>Checks <c>CornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new InfoBadge()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.CornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(InfoBadge.CornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(InfoBadge.CornerRadiusProperty.Name).IsEqualTo(nameof(InfoBadge.CornerRadius));
    }

    /// <summary>Checks <c>Icon</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new InfoBadge()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Icon = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Icon,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(InfoBadge.IconProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(InfoBadge.IconProperty.Name).IsEqualTo(nameof(InfoBadge.Icon));
    }
}
