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

/// <summary>Properties of <see cref="BreadcrumbBarItem"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class BreadcrumbBarItemPropertyTests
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
            Gen.Const(static () => new BreadcrumbBarItem()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Icon = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Icon,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BreadcrumbBarItem.IconProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BreadcrumbBarItem.IconProperty.Name).IsEqualTo(nameof(BreadcrumbBarItem.Icon));
    }

    /// <summary>Checks <c>IconMargin</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconMargin_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BreadcrumbBarItem()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.Thickness(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IconMargin = value;
                return EqualityComparer<global::Avalonia.Thickness>.Default.Equals(
                    target.IconMargin,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BreadcrumbBarItem.IconMarginProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BreadcrumbBarItem.IconMarginProperty.Name).IsEqualTo(nameof(BreadcrumbBarItem.IconMargin));
    }

    /// <summary>Checks <c>IsLast</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsLast_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BreadcrumbBarItem()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsLast = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsLast,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BreadcrumbBarItem.IsLastProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BreadcrumbBarItem.IsLastProperty.Name).IsEqualTo(nameof(BreadcrumbBarItem.IsLast));
    }
}
