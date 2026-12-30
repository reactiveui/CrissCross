// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using FontTypography = CrissCross.Reactive.WinUI.UI.Controls.FontTypography;
using TextBlockFontTypographyExtensions = CrissCross.Reactive.WinUI.UI.Extensions.TextBlockFontTypographyExtensions;
using UiApplication = CrissCross.Reactive.WinUI.UI.UiApplication;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using FontTypography = CrissCross.WinUI.UI.Controls.FontTypography;
using TextBlockFontTypographyExtensions = CrissCross.WinUI.UI.Extensions.TextBlockFontTypographyExtensions;
using UiApplication = CrissCross.WinUI.UI.UiApplication;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>TextBlockFontTypographyExtensions</c>.</summary>
public sealed class TextBlockFontTypographyExtensionsPropertyTests
{
    /// <summary>Every typography names a text style that the application has.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToResourceValue_NamesATextStyleOfTheApplication() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Enum<FontTypography>(),
            static (_, typography) => UiApplication.Current.TryFindResource(TextBlockFontTypographyExtensions.ToResourceValue(typography)) is Microsoft.UI.Xaml.Style)).IsTrue();
}
