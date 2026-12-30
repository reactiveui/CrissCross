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
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="PersonPicture"/>.</summary>
public sealed partial class PersonPicturePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PersonPicture(),
                SettingCheck.Of<PersonPicture, string>(
                    nameof(PersonPicture.BadgeGlyph),
                    Gen.String,
                    static (owner, value) => owner.BadgeGlyph = value,
                    static owner => owner.BadgeGlyph),
                SettingCheck.Of<PersonPicture, string>(
                    nameof(PersonPicture.BadgeGlyph),
                    Gen.String,
                    static (owner, value) => owner.SetValue(PersonPicture.BadgeGlyphProperty, value),
                    static owner => owner.BadgeGlyph),
                SettingCheck.Of<PersonPicture, ImageSource?>(
                    nameof(PersonPicture.BadgeImageSource),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.BadgeImageSource = value,
                    static owner => owner.BadgeImageSource),
                SettingCheck.Of<PersonPicture, ImageSource?>(
                    nameof(PersonPicture.BadgeImageSource),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.SetValue(PersonPicture.BadgeImageSourceProperty, value),
                    static owner => owner.BadgeImageSource),
                SettingCheck.Of<PersonPicture, int>(
                    nameof(PersonPicture.BadgeNumber),
                    ValidValues.Whole,
                    static (owner, value) => owner.BadgeNumber = value,
                    static owner => owner.BadgeNumber),
                SettingCheck.Of<PersonPicture, int>(
                    nameof(PersonPicture.BadgeNumber),
                    ValidValues.Whole,
                    static (owner, value) => owner.SetValue(PersonPicture.BadgeNumberProperty, value),
                    static owner => owner.BadgeNumber),
                SettingCheck.Of<PersonPicture, string>(
                    nameof(PersonPicture.BadgeText),
                    Gen.String,
                    static (owner, value) => owner.BadgeText = value,
                    static owner => owner.BadgeText),
                SettingCheck.Of<PersonPicture, string>(
                    nameof(PersonPicture.BadgeText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(PersonPicture.BadgeTextProperty, value),
                    static owner => owner.BadgeText)) > 0)).IsTrue();

    /// <summary>Checks the settings from DisplayName on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromDisplayName_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PersonPicture(),
                SettingCheck.Of<PersonPicture, string>(
                    nameof(PersonPicture.DisplayName),
                    Gen.String,
                    static (owner, value) => owner.DisplayName = value,
                    static owner => owner.DisplayName),
                SettingCheck.Of<PersonPicture, string>(
                    nameof(PersonPicture.DisplayName),
                    Gen.String,
                    static (owner, value) => owner.SetValue(PersonPicture.DisplayNameProperty, value),
                    static owner => owner.DisplayName),
                SettingCheck.Of<PersonPicture, string>(nameof(PersonPicture.Initials), Gen.String, static (owner, value) => owner.Initials = value, static owner => owner.Initials),
                SettingCheck.Of<PersonPicture, string>(
                    nameof(PersonPicture.Initials),
                    Gen.String,
                    static (owner, value) => owner.SetValue(PersonPicture.InitialsProperty, value),
                    static owner => owner.Initials),
                SettingCheck.Of<PersonPicture, bool>(nameof(PersonPicture.IsGroup), Gen.Bool, static (owner, value) => owner.IsGroup = value, static owner => owner.IsGroup),
                SettingCheck.Of<PersonPicture, bool>(
                    nameof(PersonPicture.IsGroup),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(PersonPicture.IsGroupProperty, value),
                    static owner => owner.IsGroup),
                SettingCheck.Of<PersonPicture, ImageSource?>(
                    nameof(PersonPicture.ProfilePicture),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.ProfilePicture = value,
                    static owner => owner.ProfilePicture),
                SettingCheck.Of<PersonPicture, ImageSource?>(
                    nameof(PersonPicture.ProfilePicture),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.SetValue(PersonPicture.ProfilePictureProperty, value),
                    static owner => owner.ProfilePicture)) > 0)).IsTrue();
}
