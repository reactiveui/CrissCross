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
using TitleBarButton = CrissCross.Reactive.WinUI.UI.Controls.TitleBarButton;
using TitleBarButtonType = CrissCross.Reactive.WinUI.UI.Controls.TitleBarButtonType;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using TitleBarButton = CrissCross.WinUI.UI.Controls.TitleBarButton;
using TitleBarButtonType = CrissCross.WinUI.UI.Controls.TitleBarButtonType;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="TitleBarButton"/>.</summary>
public sealed partial class TitleBarButtonPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TitleBarButton(),
                SettingCheck.Of<TitleBarButton, TitleBarButtonType>(
                    nameof(TitleBarButton.ButtonType),
                    Gen.Enum<TitleBarButtonType>(),
                    static (owner, value) => owner.ButtonType = value,
                    static owner => owner.ButtonType),
                SettingCheck.Of<TitleBarButton, TitleBarButtonType>(
                    nameof(TitleBarButton.ButtonType),
                    Gen.Enum<TitleBarButtonType>(),
                    static (owner, value) => owner.SetValue(TitleBarButton.ButtonTypeProperty, value),
                    static owner => owner.ButtonType),
                SettingCheck.Of<TitleBarButton, Brush?>(
                    nameof(TitleBarButton.ButtonsForeground),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.ButtonsForeground = value,
                    static owner => owner.ButtonsForeground),
                SettingCheck.Of<TitleBarButton, Brush?>(
                    nameof(TitleBarButton.ButtonsForeground),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.SetValue(TitleBarButton.ButtonsForegroundProperty, value),
                    static owner => owner.ButtonsForeground),
                SettingCheck.Of<TitleBarButton, Brush?>(
                    nameof(TitleBarButton.MouseOverButtonsForeground),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.MouseOverButtonsForeground = value,
                    static owner => owner.MouseOverButtonsForeground),
                SettingCheck.Of<TitleBarButton, Brush?>(
                    nameof(TitleBarButton.MouseOverButtonsForeground),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.SetValue(TitleBarButton.MouseOverButtonsForegroundProperty, value),
                    static owner => owner.MouseOverButtonsForeground)) > 0)).IsTrue();

    /// <summary>The drawn color is the hover color while the button is hovered, and otherwise the color of the picture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderButtonsForeground_FollowsTheHover()
    {
        var failures = 0;
        var inputs = 0;
        var brush = GeneratedColors.Brush.Null();
        Gen.Select(brush, brush, brush, Drawn.Of).Sample(
            (normal, over, drawn) =>
            {
                inputs++;
                var button = new TitleBarButton { ButtonsForeground = normal, MouseOverButtonsForeground = over };
                var holds = ReferenceEquals(button.RenderButtonsForeground, normal);
                button.Hover();
                holds &= ReferenceEquals(button.RenderButtonsForeground, over ?? normal);
                button.RemoveHover();
                holds &= ReferenceEquals(button.RenderButtonsForeground, normal);
                button.RenderButtonsForeground = drawn;
                holds &= ReferenceEquals(button.RenderButtonsForeground, drawn);
                failures += holds ? 0 : 1;
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }
}
