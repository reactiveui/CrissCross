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
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="SymbolIcon"/>.</summary>
public sealed class SymbolIconPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new SymbolIcon(),
                SettingCheck.Of<SymbolIcon, SymbolRegular>(
                    nameof(SymbolIcon.Symbol),
                    Gen.Enum<SymbolRegular>(),
                    static (owner, value) => owner.Symbol = value,
                    static owner => owner.Symbol),
                SettingCheck.Of<SymbolIcon, SymbolRegular>(
                    nameof(SymbolIcon.Symbol),
                    Gen.Enum<SymbolRegular>(),
                    static (owner, value) => owner.SetValue(SymbolIcon.SymbolProperty, value),
                    static owner => owner.Symbol),
                SettingCheck.Of<SymbolIcon, bool>(nameof(SymbolIcon.Filled), Gen.Bool, static (owner, value) => owner.Filled = value, static owner => owner.Filled),
                SettingCheck.Of<SymbolIcon, bool>(
                    nameof(SymbolIcon.Filled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(SymbolIcon.FilledProperty, value),
                    static owner => owner.Filled)) > 0)).IsTrue();
}
