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
using CardControl = CrissCross.Reactive.WinUI.UI.Controls.CardControl;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CardControl = CrissCross.WinUI.UI.Controls.CardControl;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="CardControl"/>.</summary>
public sealed partial class CardControlPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CardControl(),
                SettingCheck.Of<CardControl, object?>(
                    nameof(CardControl.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.Header = value,
                    static owner => owner.Header),
                SettingCheck.Of<CardControl, object?>(
                    nameof(CardControl.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(CardControl.HeaderProperty, value),
                    static owner => owner.Header),
                SettingCheck.Of<CardControl, IconElement?>(
                    nameof(CardControl.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<CardControl, IconElement?>(
                    nameof(CardControl.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(CardControl.IconProperty, value),
                    static owner => owner.Icon)) > 0)).IsTrue();
}
