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
using CrissCross.Reactive.WinUI.UI.Markup;
using SymbolIconExtension = CrissCross.Reactive.WinUI.UI.Markup.SymbolIconExtension;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Markup;
using SymbolIconExtension = CrissCross.WinUI.UI.Markup.SymbolIconExtension;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="SymbolIconExtension"/>.</summary>
public sealed partial class SymbolIconExtensionPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new SymbolIconExtension(),
                SettingCheck.Of<SymbolIconExtension, SymbolRegular>(
                    nameof(SymbolIconExtension.Symbol),
                    Gen.Enum<SymbolRegular>(),
                    static (owner, value) => owner.Symbol = value,
                    static owner => owner.Symbol),
                SettingCheck.Of<SymbolIconExtension, bool>(
                    nameof(SymbolIconExtension.Filled),
                    Gen.Bool,
                    static (owner, value) => owner.Filled = value,
                    static owner => owner.Filled),
                SettingCheck.Of<SymbolIconExtension, double>(
                    nameof(SymbolIconExtension.FontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.FontSize = value,
                    static owner => owner.FontSize)) > 0)).IsTrue();
}
