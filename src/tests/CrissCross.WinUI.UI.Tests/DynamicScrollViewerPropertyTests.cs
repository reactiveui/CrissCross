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
using DynamicScrollViewer = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollViewer;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using DynamicScrollViewer = CrissCross.WinUI.UI.Controls.DynamicScrollViewer;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="DynamicScrollViewer"/>.</summary>
public sealed partial class DynamicScrollViewerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DynamicScrollViewer(),
                SettingCheck.Of<DynamicScrollViewer, bool>(
                    nameof(DynamicScrollViewer.IsScrollingVertically),
                    Gen.Bool,
                    static (owner, value) => owner.IsScrollingVertically = value,
                    static owner => owner.IsScrollingVertically),
                SettingCheck.Of<DynamicScrollViewer, bool>(
                    nameof(DynamicScrollViewer.IsScrollingVertically),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(DynamicScrollViewer.IsScrollingVerticallyProperty, value),
                    static owner => owner.IsScrollingVertically),
                SettingCheck.Of<DynamicScrollViewer, bool>(
                    nameof(DynamicScrollViewer.IsScrollingHorizontally),
                    Gen.Bool,
                    static (owner, value) => owner.IsScrollingHorizontally = value,
                    static owner => owner.IsScrollingHorizontally),
                SettingCheck.Of<DynamicScrollViewer, bool>(
                    nameof(DynamicScrollViewer.IsScrollingHorizontally),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(DynamicScrollViewer.IsScrollingHorizontallyProperty, value),
                    static owner => owner.IsScrollingHorizontally),
                SettingCheck.Of<DynamicScrollViewer, double>(
                    nameof(DynamicScrollViewer.MinimalChange),
                    ValidValues.Number,
                    static (owner, value) => owner.MinimalChange = value,
                    static owner => owner.MinimalChange),
                SettingCheck.Of<DynamicScrollViewer, double>(
                    nameof(DynamicScrollViewer.MinimalChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(DynamicScrollViewer.MinimalChangeProperty, value),
                    static owner => owner.MinimalChange),
                SettingCheck.Of<DynamicScrollViewer, int>(
                    nameof(DynamicScrollViewer.Timeout),
                    ValidValues.Count,
                    static (owner, value) => owner.Timeout = value,
                    static owner => owner.Timeout),
                SettingCheck.Of<DynamicScrollViewer, int>(
                    nameof(DynamicScrollViewer.Timeout),
                    ValidValues.Count,
                    static (owner, value) => owner.SetValue(DynamicScrollViewer.TimeoutProperty, value),
                    static owner => owner.Timeout)) > 0)).IsTrue();
}
