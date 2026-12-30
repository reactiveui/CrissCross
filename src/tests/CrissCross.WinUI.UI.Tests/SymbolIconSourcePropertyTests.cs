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
using SymbolIconSource = CrissCross.Reactive.WinUI.UI.Controls.SymbolIconSource;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using SymbolIconSource = CrissCross.WinUI.UI.Controls.SymbolIconSource;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="SymbolIconSource"/>.</summary>
public sealed class SymbolIconSourcePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new SymbolIconSource(),
                SettingCheck.Of<SymbolIconSource, SymbolRegular>(
                    nameof(SymbolIconSource.Symbol),
                    Gen.Enum<SymbolRegular>(),
                    static (owner, value) => owner.Symbol = value,
                    static owner => owner.Symbol),
                SettingCheck.Of<SymbolIconSource, SymbolRegular>(
                    nameof(SymbolIconSource.Symbol),
                    Gen.Enum<SymbolRegular>(),
                    static (owner, value) => owner.SetValue(SymbolIconSource.SymbolProperty, value),
                    static owner => owner.Symbol),
                SettingCheck.Of<SymbolIconSource, bool>(nameof(SymbolIconSource.Filled), Gen.Bool, static (owner, value) => owner.Filled = value, static owner => owner.Filled),
                SettingCheck.Of<SymbolIconSource, bool>(
                    nameof(SymbolIconSource.Filled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(SymbolIconSource.FilledProperty, value),
                    static owner => owner.Filled)) > 0)).IsTrue();
}
