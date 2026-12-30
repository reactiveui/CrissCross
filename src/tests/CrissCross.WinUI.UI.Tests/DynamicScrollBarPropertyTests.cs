// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using DynamicScrollBar = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using DynamicScrollBar = CrissCross.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="DynamicScrollBar"/>.</summary>
public sealed partial class DynamicScrollBarPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DynamicScrollBar(),
                SettingCheck.Of<DynamicScrollBar, bool>(
                    nameof(DynamicScrollBar.IsScrolling),
                    Gen.Bool,
                    static (owner, value) => owner.IsScrolling = value,
                    static owner => owner.IsScrolling),
                SettingCheck.Of<DynamicScrollBar, bool>(
                    nameof(DynamicScrollBar.IsScrolling),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(DynamicScrollBar.IsScrollingProperty, value),
                    static owner => owner.IsScrolling),
                SettingCheck.Of<DynamicScrollBar, int>(
                    nameof(DynamicScrollBar.Timeout),
                    ValidValues.Count,
                    static (owner, value) => owner.Timeout = value,
                    static owner => owner.Timeout),
                SettingCheck.Of<DynamicScrollBar, int>(
                    nameof(DynamicScrollBar.Timeout),
                    ValidValues.Count,
                    static (owner, value) => owner.SetValue(DynamicScrollBar.TimeoutProperty, value),
                    static owner => owner.Timeout),
                SettingCheck.Of<DynamicScrollBar, Orientation>(
                    nameof(DynamicScrollBar.Orientation),
                    Gen.Enum<Orientation>(),
                    static (owner, value) => owner.Orientation = value,
                    static owner => owner.Orientation),
                SettingCheck.Of<DynamicScrollBar, Orientation>(
                    nameof(DynamicScrollBar.Orientation),
                    Gen.Enum<Orientation>(),
                    static (owner, value) => owner.SetValue(DynamicScrollBar.OrientationProperty, value),
                    static owner => owner.Orientation)) > 0)).IsTrue();

    /// <summary>Checks IsInteracted, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task IsInteracted_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DynamicScrollBar(),
                SettingCheck.Of<DynamicScrollBar, bool>(
                    nameof(DynamicScrollBar.IsInteracted),
                    Gen.Bool,
                    static (owner, value) => owner.IsInteracted = value,
                    static owner => owner.IsInteracted),
                SettingCheck.Of<DynamicScrollBar, bool>(
                    nameof(DynamicScrollBar.IsInteracted),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(DynamicScrollBar.IsInteractedProperty, value),
                    static owner => owner.IsInteracted)) > 0)).IsTrue();

    /// <summary>Checks the settings from ViewportSize on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromViewportSize_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DynamicScrollBar(),
                SettingCheck.Of<DynamicScrollBar, double>(
                    nameof(DynamicScrollBar.ViewportSize),
                    ValidValues.Length,
                    static (owner, value) => owner.ViewportSize = value,
                    static owner => owner.ViewportSize),
                SettingCheck.Of<DynamicScrollBar, double>(
                    nameof(DynamicScrollBar.ViewportSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(DynamicScrollBar.ViewportSizeProperty, value),
                    static owner => owner.ViewportSize)) > 0)).IsTrue();
}
