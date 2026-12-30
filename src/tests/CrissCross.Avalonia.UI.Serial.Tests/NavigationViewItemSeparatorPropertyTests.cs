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

/// <summary>Properties of <see cref="NavigationViewItemSeparator"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class NavigationViewItemSeparatorPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>Orientation</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Orientation_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItemSeparator()),
            Gen.OneOf(Enum.GetValues<global::Avalonia.Layout.Orientation>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Orientation = value;
                return EqualityComparer<global::Avalonia.Layout.Orientation>.Default.Equals(
                    target.Orientation,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationViewItemSeparator.OrientationProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItemSeparator.OrientationProperty.Name).IsEqualTo(nameof(NavigationViewItemSeparator.Orientation));
    }
}
