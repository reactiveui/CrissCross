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
using Image = CrissCross.Reactive.WinUI.UI.Controls.Image;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Image = CrissCross.WinUI.UI.Controls.Image;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Image"/>.</summary>
public sealed partial class ImagePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Image(),
                SettingCheck.Of<Image, ImageSource?>(
                    nameof(Image.Source),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.Source = value,
                    static owner => owner.Source),
                SettingCheck.Of<Image, ImageSource?>(
                    nameof(Image.Source),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.SetValue(Image.SourceProperty, value),
                    static owner => owner.Source),
                SettingCheck.Of<Image, Stretch>(nameof(Image.Stretch), Gen.Enum<Stretch>(), static (owner, value) => owner.Stretch = value, static owner => owner.Stretch),
                SettingCheck.Of<Image, Stretch>(
                    nameof(Image.Stretch),
                    Gen.Enum<Stretch>(),
                    static (owner, value) => owner.SetValue(Image.StretchProperty, value),
                    static owner => owner.Stretch),
                SettingCheck.Of<Image, StretchDirection>(
                    nameof(Image.StretchDirection),
                    Gen.Enum<StretchDirection>(),
                    static (owner, value) => owner.StretchDirection = value,
                    static owner => owner.StretchDirection),
                SettingCheck.Of<Image, StretchDirection>(
                    nameof(Image.StretchDirection),
                    Gen.Enum<StretchDirection>(),
                    static (owner, value) => owner.SetValue(Image.StretchDirectionProperty, value),
                    static owner => owner.StretchDirection)) > 0)).IsTrue();
}
