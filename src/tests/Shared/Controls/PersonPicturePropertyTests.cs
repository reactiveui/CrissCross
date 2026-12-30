// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Controls;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using CrissCross.WPF.UI.Controls;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>PersonPicture</c>.</summary>
public sealed partial class PersonPicturePropertyTests
{
    /// <summary>Verifies BadgeGlyph keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadgeGlyph_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PersonPicture(),
            PersonPicture.BadgeGlyphProperty,
            UiValues.Text,
            static (owner, value) => owner.BadgeGlyph = value,
            static owner => owner.BadgeGlyph)).IsTrue();

    /// <summary>Verifies BadgeImageSource reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadgeImageSource_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PersonPicture(),
            PersonPicture.BadgeImageSourceProperty,
            static owner => owner.BadgeImageSource)).IsTrue();

    /// <summary>Verifies BadgeNumber keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadgeNumber_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PersonPicture(),
            PersonPicture.BadgeNumberProperty,
            UiValues.Count,
            static (owner, value) => owner.BadgeNumber = value,
            static owner => owner.BadgeNumber)).IsTrue();

    /// <summary>Verifies BadgeText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadgeText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PersonPicture(),
            PersonPicture.BadgeTextProperty,
            UiValues.Text,
            static (owner, value) => owner.BadgeText = value,
            static owner => owner.BadgeText)).IsTrue();

    /// <summary>Verifies DisplayName keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayName_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PersonPicture(),
            PersonPicture.DisplayNameProperty,
            UiValues.Text,
            static (owner, value) => owner.DisplayName = value,
            static owner => owner.DisplayName)).IsTrue();

    /// <summary>Verifies Initials keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initials_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PersonPicture(),
            PersonPicture.InitialsProperty,
            UiValues.Text,
            static (owner, value) => owner.Initials = value,
            static owner => owner.Initials)).IsTrue();

    /// <summary>Verifies IsGroup keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsGroup_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PersonPicture(),
            PersonPicture.IsGroupProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsGroup = value,
            static owner => owner.IsGroup)).IsTrue();

    /// <summary>Verifies ProfilePicture reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProfilePicture_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PersonPicture(),
            PersonPicture.ProfilePictureProperty,
            static owner => owner.ProfilePicture)).IsTrue();

    /// <summary>Verifies TemplateSettings reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateSettings_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PersonPicture(),
            PersonPicture.TemplateSettingsProperty,
            static owner => owner.TemplateSettings)).IsTrue();
}
