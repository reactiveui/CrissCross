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
using ImageIconExtension = CrissCross.Reactive.WinUI.UI.Markup.ImageIconExtension;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Markup;
using ImageIconExtension = CrissCross.WinUI.UI.Markup.ImageIconExtension;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ImageIconExtension"/>.</summary>
public sealed partial class ImageIconExtensionPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ImageIconExtension(),
                SettingCheck.Of<ImageIconExtension, ImageSource?>(
                    nameof(ImageIconExtension.Source),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.Source = value,
                    static owner => owner.Source),
                SettingCheck.Of<ImageIconExtension, double>(
                    nameof(ImageIconExtension.Width),
                    ValidValues.Length,
                    static (owner, value) => owner.Width = value,
                    static owner => owner.Width),
                SettingCheck.Of<ImageIconExtension, double>(
                    nameof(ImageIconExtension.Height),
                    ValidValues.Length,
                    static (owner, value) => owner.Height = value,
                    static owner => owner.Height)) > 0)).IsTrue();
}
