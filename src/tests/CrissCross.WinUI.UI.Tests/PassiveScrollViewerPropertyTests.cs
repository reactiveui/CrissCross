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
using PassiveScrollViewer = CrissCross.Reactive.WinUI.UI.Controls.PassiveScrollViewer;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using PassiveScrollViewer = CrissCross.WinUI.UI.Controls.PassiveScrollViewer;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="PassiveScrollViewer"/>.</summary>
public sealed partial class PassiveScrollViewerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PassiveScrollViewer(),
                SettingCheck.Of<PassiveScrollViewer, bool>(
                    nameof(PassiveScrollViewer.IsScrollSpillEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.IsScrollSpillEnabled = value,
                    static owner => owner.IsScrollSpillEnabled),
                SettingCheck.Of<PassiveScrollViewer, bool>(
                    nameof(PassiveScrollViewer.IsScrollSpillEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(PassiveScrollViewer.IsScrollSpillEnabledProperty, value),
                    static owner => owner.IsScrollSpillEnabled),
                SettingCheck.Of<PassiveScrollViewer, ScrollBarVisibility>(
                    nameof(PassiveScrollViewer.VerticalScrollBarVisibility),
                    Gen.Enum<ScrollBarVisibility>(),
                    static (owner, value) => owner.VerticalScrollBarVisibility = value,
                    static owner => owner.VerticalScrollBarVisibility),
                SettingCheck.Of<PassiveScrollViewer, ScrollBarVisibility>(
                    nameof(PassiveScrollViewer.VerticalScrollBarVisibility),
                    Gen.Enum<ScrollBarVisibility>(),
                    static (owner, value) => owner.SetValue(PassiveScrollViewer.VerticalScrollBarVisibilityProperty, value),
                    static owner => owner.VerticalScrollBarVisibility),
                SettingCheck.Of<PassiveScrollViewer, ScrollBarVisibility>(
                    nameof(PassiveScrollViewer.HorizontalScrollBarVisibility),
                    Gen.Enum<ScrollBarVisibility>(),
                    static (owner, value) => owner.HorizontalScrollBarVisibility = value,
                    static owner => owner.HorizontalScrollBarVisibility),
                SettingCheck.Of<PassiveScrollViewer, ScrollBarVisibility>(
                    nameof(PassiveScrollViewer.HorizontalScrollBarVisibility),
                    Gen.Enum<ScrollBarVisibility>(),
                    static (owner, value) => owner.SetValue(PassiveScrollViewer.HorizontalScrollBarVisibilityProperty, value),
                    static owner => owner.HorizontalScrollBarVisibility),
                SettingCheck.Of<PassiveScrollViewer, ScrollMode>(
                    nameof(PassiveScrollViewer.VerticalScrollMode),
                    Gen.Enum<ScrollMode>(),
                    static (owner, value) => owner.VerticalScrollMode = value,
                    static owner => owner.VerticalScrollMode),
                SettingCheck.Of<PassiveScrollViewer, ScrollMode>(
                    nameof(PassiveScrollViewer.VerticalScrollMode),
                    Gen.Enum<ScrollMode>(),
                    static (owner, value) => owner.SetValue(PassiveScrollViewer.VerticalScrollModeProperty, value),
                    static owner => owner.VerticalScrollMode)) > 0)).IsTrue();

    /// <summary>Checks the settings from HorizontalScrollMode on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromHorizontalScrollMode_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PassiveScrollViewer(),
                SettingCheck.Of<PassiveScrollViewer, ScrollMode>(
                    nameof(PassiveScrollViewer.HorizontalScrollMode),
                    Gen.Enum<ScrollMode>(),
                    static (owner, value) => owner.HorizontalScrollMode = value,
                    static owner => owner.HorizontalScrollMode),
                SettingCheck.Of<PassiveScrollViewer, ScrollMode>(
                    nameof(PassiveScrollViewer.HorizontalScrollMode),
                    Gen.Enum<ScrollMode>(),
                    static (owner, value) => owner.SetValue(PassiveScrollViewer.HorizontalScrollModeProperty, value),
                    static owner => owner.HorizontalScrollMode)) > 0)).IsTrue();
}
