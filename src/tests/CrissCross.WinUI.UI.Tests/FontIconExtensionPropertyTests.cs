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
using CrissCross.Reactive.WinUI.UI.Markup;
using FontIconExtension = CrissCross.Reactive.WinUI.UI.Markup.FontIconExtension;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Markup;
using FontIconExtension = CrissCross.WinUI.UI.Markup.FontIconExtension;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="FontIconExtension"/>.</summary>
public sealed partial class FontIconExtensionPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new FontIconExtension(),
                SettingCheck.Of<FontIconExtension, string?>(
                    nameof(FontIconExtension.Glyph),
                    Gen.String.Null(),
                    static (owner, value) => owner.Glyph = value,
                    static owner => owner.Glyph),
                SettingCheck.Of<FontIconExtension, FontFamily>(
                    nameof(FontIconExtension.FontFamily),
                    Gen.OneOf("Arial", "Calibri").Select(static font => new FontFamily(font)),
                    static (owner, value) => owner.FontFamily = value,
                    static owner => owner.FontFamily),
                SettingCheck.Of<FontIconExtension, double>(
                    nameof(FontIconExtension.FontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.FontSize = value,
                    static owner => owner.FontSize)) > 0)).IsTrue();
}
