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
using CardExpander = CrissCross.Reactive.WinUI.UI.Controls.CardExpander;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CardExpander = CrissCross.WinUI.UI.Controls.CardExpander;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="CardExpander"/>.</summary>
public sealed partial class CardExpanderPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CardExpander(),
                SettingCheck.Of<CardExpander, IconElement?>(
                    nameof(CardExpander.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<CardExpander, IconElement?>(
                    nameof(CardExpander.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(CardExpander.IconProperty, value),
                    static owner => owner.Icon),
                SettingCheck.Of<CardExpander, Thickness>(
                    nameof(CardExpander.ContentPadding),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.ContentPadding = value,
                    static owner => owner.ContentPadding),
                SettingCheck.Of<CardExpander, Thickness>(
                    nameof(CardExpander.ContentPadding),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.SetValue(CardExpander.ContentPaddingProperty, value),
                    static owner => owner.ContentPadding)) > 0)).IsTrue();
}
