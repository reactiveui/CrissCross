// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using TextColor = CrissCross.Reactive.WinUI.UI.Controls.TextColor;
using TextColorExtensions = CrissCross.Reactive.WinUI.UI.Extensions.TextColorExtensions;
using UiApplication = CrissCross.Reactive.WinUI.UI.UiApplication;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using TextColor = CrissCross.WinUI.UI.Controls.TextColor;
using TextColorExtensions = CrissCross.WinUI.UI.Extensions.TextColorExtensions;
using UiApplication = CrissCross.WinUI.UI.UiApplication;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>TextColorExtensions</c>.</summary>
public sealed class TextColorExtensionsPropertyTests
{
    /// <summary>Every text color names a brush that the application has.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToResourceValue_NamesABrushOfTheApplication() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Enum<TextColor>(),
            static (_, color) => UiApplication.Current.TryFindResource(TextColorExtensions.ToResourceValue(color)) is Microsoft.UI.Xaml.Media.Brush)).IsTrue();
}
