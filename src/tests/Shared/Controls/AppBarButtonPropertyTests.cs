// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Xml.Linq;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using AppBarButton = CrissCross.Reactive.WinUI.UI.Controls.AppBarButton;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using AppBarButton = CrissCross.WinUI.UI.Controls.AppBarButton;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Media;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>AppBarButton</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class AppBarButtonPropertyTests
#else
public sealed partial class AppBarButtonPropertyTests
#endif
{
    /// <summary>Verifies BackgroundGlyph keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackgroundGlyph_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBarButton(),
            AppBarButton.BackgroundGlyphProperty,
            UiValues.Text,
            static (owner, value) => owner.BackgroundGlyph = value,
            static owner => owner.BackgroundGlyph)).IsTrue();

    /// <summary>Verifies BackgroundGlyphFontSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackgroundGlyphFontSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBarButton(),
            AppBarButton.BackgroundGlyphFontSizeProperty,
            UiValues.Number,
            static (owner, value) => owner.BackgroundGlyphFontSize = value,
            static owner => owner.BackgroundGlyphFontSize)).IsTrue();

    /// <summary>Verifies ElipseDiameter keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ElipseDiameter_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBarButton(),
            AppBarButton.ElipseDiameterProperty,
            UiValues.Number,
            static (owner, value) => owner.ElipseDiameter = value,
            static owner => owner.ElipseDiameter)).IsTrue();

    /// <summary>Verifies ForegroundGlyph keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForegroundGlyph_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBarButton(),
            AppBarButton.ForegroundGlyphProperty,
            UiValues.Text,
            static (owner, value) => owner.ForegroundGlyph = value,
            static owner => owner.ForegroundGlyph)).IsTrue();

    /// <summary>Verifies ForegroundGlyphColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForegroundGlyphColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBarButton(),
            AppBarButton.ForegroundGlyphColorProperty,
            UiValues.Paint,
            static (owner, value) => owner.ForegroundGlyphColor = value,
            static owner => owner.ForegroundGlyphColor)).IsTrue();

    /// <summary>Verifies ForegroundGlyphFontSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForegroundGlyphFontSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBarButton(),
            AppBarButton.ForegroundGlyphFontSizeProperty,
            UiValues.Number,
            static (owner, value) => owner.ForegroundGlyphFontSize = value,
            static owner => owner.ForegroundGlyphFontSize)).IsTrue();

    /// <summary>Verifies Icon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBarButton(),
            AppBarButton.IconProperty,
            Gen.Enum<AppBarIcons>(),
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon)).IsTrue();

    /// <summary>Verifies IconData keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconData_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBarButton(),
            AppBarButton.IconDataProperty,
            ObjectValues.OptionalShapes,
            static (owner, value) => owner.IconData = value,
            static owner => owner.IconData)).IsTrue();

    /// <summary>Verifies IconHeight keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconHeight_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBarButton(),
            AppBarButton.IconHeightProperty,
            UiValues.Number,
            static (owner, value) => owner.IconHeight = value,
            static owner => owner.IconHeight)).IsTrue();

    /// <summary>Verifies IconWidth keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconWidth_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBarButton(),
            AppBarButton.IconWidthProperty,
            UiValues.Number,
            static (owner, value) => owner.IconWidth = value,
            static owner => owner.IconWidth)).IsTrue();

    /// <summary>Verifies every icon loads a shape from the embedded assets, and no icon clears it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_LoadsAShapeForEveryValue()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var button = new AppBarButton();
            foreach (var icon in Enum.GetValues<AppBarIcons>())
            {
                button.Icon = icon;
                if (icon == AppBarIcons.None ? button.IconData is not null : button.IconData is null || button.IconData.Bounds.IsEmpty)
                {
                    return false;
                }
            }

            button.Icon = AppBarIcons.None;
            return button.IconData is null;
        }
    }

    /// <summary>Verifies a value outside the enumeration is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RefusesAValueWithoutAResource()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            try
            {
                new AppBarButton().Icon = (AppBarIcons)int.MaxValue;
                return false;
            }
            catch (ArgumentOutOfRangeException)
            {
                return true;
            }
        }
    }
}
