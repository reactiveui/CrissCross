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
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Controls;
using NavigationViewContentPresenter = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewContentPresenter;
using Transition = CrissCross.Reactive.WinUI.UI.Animations.Transition;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Controls;
using NavigationViewContentPresenter = CrissCross.WinUI.UI.Controls.NavigationViewContentPresenter;
using Transition = CrissCross.WinUI.UI.Animations.Transition;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="NavigationViewContentPresenter"/>.</summary>
public sealed partial class NavigationViewContentPresenterPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationViewContentPresenter(),
                SettingCheck.Of<NavigationViewContentPresenter, int>(
                    nameof(NavigationViewContentPresenter.TransitionDuration),
                    ValidValues.Count,
                    static (owner, value) => owner.TransitionDuration = value,
                    static owner => owner.TransitionDuration),
                SettingCheck.Of<NavigationViewContentPresenter, int>(
                    nameof(NavigationViewContentPresenter.TransitionDuration),
                    ValidValues.Count,
                    static (owner, value) => owner.SetValue(NavigationViewContentPresenter.TransitionDurationProperty, value),
                    static owner => owner.TransitionDuration),
                SettingCheck.Of<NavigationViewContentPresenter, Transition>(
                    nameof(NavigationViewContentPresenter.Transition),
                    Gen.Enum<Transition>(),
                    static (owner, value) => owner.Transition = value,
                    static owner => owner.Transition),
                SettingCheck.Of<NavigationViewContentPresenter, Transition>(
                    nameof(NavigationViewContentPresenter.Transition),
                    Gen.Enum<Transition>(),
                    static (owner, value) => owner.SetValue(NavigationViewContentPresenter.TransitionProperty, value),
                    static owner => owner.Transition)) > 0)).IsTrue();
}
