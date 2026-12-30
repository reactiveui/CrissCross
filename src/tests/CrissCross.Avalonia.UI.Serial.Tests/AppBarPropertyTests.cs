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

/// <summary>Properties of <see cref="AppBar"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class AppBarPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>AppBarEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.AppBarEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.AppBarEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBar.AppBarEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBar.AppBarEnabledProperty.Name).IsEqualTo(nameof(AppBar.AppBarEnabled));
    }

    /// <summary>Checks <c>AppBarIsSticky</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarIsSticky_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.AppBarIsSticky = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.AppBarIsSticky,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBar.AppBarIsStickyProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBar.AppBarIsStickyProperty.Name).IsEqualTo(nameof(AppBar.AppBarIsSticky));
    }

    /// <summary>Checks <c>AppBarHeight</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarHeight_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBar()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.AppBarHeight = value;
                return EqualityComparer<double>.Default.Equals(
                    target.AppBarHeight,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBar.AppBarHeightProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBar.AppBarHeightProperty.Name).IsEqualTo(nameof(AppBar.AppBarHeight));
    }

    /// <summary>Checks <c>IsOpen</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsOpen_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AppBar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsOpen = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsOpen,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AppBar.IsOpenProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AppBar.IsOpenProperty.Name).IsEqualTo(nameof(AppBar.IsOpen));
    }
}
