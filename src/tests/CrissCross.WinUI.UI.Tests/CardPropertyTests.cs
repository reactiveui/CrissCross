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
using Card = CrissCross.Reactive.WinUI.UI.Controls.Card;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Card = CrissCross.WinUI.UI.Controls.Card;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Card"/>.</summary>
public sealed partial class CardPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Card(),
                SettingCheck.Of<Card, object?>(
                    nameof(Card.Footer),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.Footer = value,
                    static owner => owner.Footer),
                SettingCheck.Of<Card, object?>(
                    nameof(Card.Footer),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(Card.FooterProperty, value),
                    static owner => owner.Footer),
                SettingCheck.Of<Card, object?>(
                    nameof(Card.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.Header = value,
                    static owner => owner.Header),
                SettingCheck.Of<Card, object?>(
                    nameof(Card.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(Card.HeaderProperty, value),
                    static owner => owner.Header)) > 0)).IsTrue();
}
