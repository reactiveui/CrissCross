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
using CrissCross.Reactive.WinUI.UI.Behaviors;
using TextBoxFocusBehavior = CrissCross.Reactive.WinUI.UI.Behaviors.TextBoxFocusBehavior;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Behaviors;
using TextBoxFocusBehavior = CrissCross.WinUI.UI.Behaviors.TextBoxFocusBehavior;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="TextBoxFocusBehavior"/>.</summary>
public sealed partial class TextBoxFocusBehaviorPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TextBoxFocusBehavior(),
                SettingCheck.Of<TextBoxFocusBehavior, bool>(
                    nameof(TextBoxFocusBehavior.SelectOnMouseClick),
                    Gen.Bool,
                    static (owner, value) => owner.SelectOnMouseClick = value,
                    static owner => owner.SelectOnMouseClick),
                SettingCheck.Of<TextBoxFocusBehavior, bool>(
                    nameof(TextBoxFocusBehavior.SelectOnMouseClick),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TextBoxFocusBehavior.SelectOnMouseClickProperty, value),
                    static owner => owner.SelectOnMouseClick),
                SettingCheck.Of<TextBoxFocusBehavior, bool>(
                    nameof(TextBoxFocusBehavior.ConfirmOnEnter),
                    Gen.Bool,
                    static (owner, value) => owner.ConfirmOnEnter = value,
                    static owner => owner.ConfirmOnEnter),
                SettingCheck.Of<TextBoxFocusBehavior, bool>(
                    nameof(TextBoxFocusBehavior.ConfirmOnEnter),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TextBoxFocusBehavior.ConfirmOnEnterProperty, value),
                    static owner => owner.ConfirmOnEnter),
                SettingCheck.Of<TextBoxFocusBehavior, bool>(
                    nameof(TextBoxFocusBehavior.DeselectOnFocusLoss),
                    Gen.Bool,
                    static (owner, value) => owner.DeselectOnFocusLoss = value,
                    static owner => owner.DeselectOnFocusLoss),
                SettingCheck.Of<TextBoxFocusBehavior, bool>(
                    nameof(TextBoxFocusBehavior.DeselectOnFocusLoss),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TextBoxFocusBehavior.DeselectOnFocusLossProperty, value),
                    static owner => owner.DeselectOnFocusLoss)) > 0)).IsTrue();
}
