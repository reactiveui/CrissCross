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

/// <summary>Properties of <see cref="NavigationControls"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class NavigationControlsPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>CanGoBack</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanGoBack_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationControls()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CanGoBack = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.CanGoBack,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationControls.CanGoBackProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationControls.CanGoBackProperty.Name).IsEqualTo(nameof(NavigationControls.CanGoBack));
    }

    /// <summary>Checks <c>CanGoForward</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanGoForward_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationControls()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CanGoForward = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.CanGoForward,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationControls.CanGoForwardProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationControls.CanGoForwardProperty.Name).IsEqualTo(nameof(NavigationControls.CanGoForward));
    }
}
