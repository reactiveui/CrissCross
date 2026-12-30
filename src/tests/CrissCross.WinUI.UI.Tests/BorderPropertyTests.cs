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
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using Grid = CrissCross.Reactive.WinUI.UI.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Border = CrissCross.WinUI.UI.Controls.Border;
using Grid = CrissCross.WinUI.UI.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Border"/>.</summary>
public sealed class BorderPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Border(),
                SettingCheck.Of<Border, UIElement?>(
                    nameof(Border.Child),
                    Gen.Const(static () => (UIElement)new Grid()).Null(),
                    static (owner, value) => owner.Child = value,
                    static owner => owner.Child),
                SettingCheck.Of<Border, UIElement?>(
                    nameof(Border.Child),
                    Gen.Const(static () => (UIElement)new Grid()).Null(),
                    static (owner, value) => owner.SetValue(Border.ChildProperty, value),
                    static owner => owner.Child)) > 0)).IsTrue();
}
