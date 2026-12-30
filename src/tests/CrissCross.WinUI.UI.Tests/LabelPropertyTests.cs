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
using Grid = CrissCross.Reactive.WinUI.UI.Controls.Grid;
using Label = CrissCross.Reactive.WinUI.UI.Controls.Label;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Grid = CrissCross.WinUI.UI.Controls.Grid;
using Label = CrissCross.WinUI.UI.Controls.Label;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Label"/>.</summary>
public sealed partial class LabelPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Label(),
                SettingCheck.Of<Label, UIElement?>(
                    nameof(Label.Target),
                    Gen.Const(static () => (UIElement)new Grid()).Null(),
                    static (owner, value) => owner.Target = value,
                    static owner => owner.Target),
                SettingCheck.Of<Label, UIElement?>(
                    nameof(Label.Target),
                    Gen.Const(static () => (UIElement)new Grid()).Null(),
                    static (owner, value) => owner.SetValue(Label.TargetProperty, value),
                    static owner => owner.Target)) > 0)).IsTrue();
}
