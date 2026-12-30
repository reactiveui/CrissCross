// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>ModernWindow</c>.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>The shortest side tried, above the smallest width and height the window allows itself.</summary>
    private const int SmallestSide = 500;

    /// <summary>The longest side tried.</summary>
    private const int LargestSide = 700;

    /// <summary>Verifies AppBarEnabled keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarEnabled_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Flag,
            static (owner, value) => owner.AppBarEnabled = value,
            static owner => owner.AppBarEnabled)).IsTrue();

    /// <summary>Verifies BackgroundContent keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackgroundContent_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Content.Null(),
            static (owner, value) => owner.BackgroundContent = value,
            static owner => owner.BackgroundContent)).IsTrue();

    /// <summary>Verifies BrowseBack keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BrowseBack_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Command.Null(),
            static (owner, value) => owner.BrowseBack = value,
            static owner => owner.BrowseBack)).IsTrue();

    /// <summary>Verifies Height keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Height_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            Gen.Int[SmallestSide, LargestSide].Select(static side => (double)side),
            static (owner, value) => owner.Height = value,
            static owner => owner.Height)).IsTrue();

    /// <summary>Verifies IsTitleVisible keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsTitleVisible_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Flag,
            static (owner, value) => owner.IsTitleVisible = value,
            static owner => owner.IsTitleVisible)).IsTrue();

    /// <summary>Verifies Logo keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Logo_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            ObjectValues.Pictures.Null(),
            static (owner, value) => owner.Logo = value,
            static owner => owner.Logo)).IsTrue();

    /// <summary>Verifies LogoData keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LogoData_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            ObjectValues.Shapes.Null(),
            static (owner, value) => owner.LogoData = value,
            static owner => owner.LogoData)).IsTrue();

    /// <summary>Verifies MainMenuVisible keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MainMenuVisible_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.MainMenuVisible = value,
            static owner => owner.MainMenuVisible)).IsTrue();

    /// <summary>Verifies MainTitle keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MainTitle_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Text,
            static (owner, value) => owner.MainTitle = value,
            static owner => owner.MainTitle)).IsTrue();

    /// <summary>Verifies MainTitleFont keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MainTitleFont_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Family,
            static (owner, value) => owner.MainTitleFont = value,
            static owner => owner.MainTitleFont)).IsTrue();

    /// <summary>Verifies MinHeight keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinHeight_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Number,
            static (owner, value) => owner.MinHeight = value,
            static owner => owner.MinHeight)).IsTrue();

    /// <summary>Verifies MinWidth keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinWidth_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Number,
            static (owner, value) => owner.MinWidth = value,
            static owner => owner.MinWidth)).IsTrue();

    /// <summary>Verifies Name keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Name_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Text,
            static (owner, value) => owner.Name = value,
            static owner => owner.Name)).IsTrue();

    /// <summary>Verifies NavBarBackButtonVisible keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavBarBackButtonVisible_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.NavBarBackButtonVisible = value,
            static owner => owner.NavBarBackButtonVisible)).IsTrue();

    /// <summary>Verifies NavBarLogoVisible keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavBarLogoVisible_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.NavBarLogoVisible = value,
            static owner => owner.NavBarLogoVisible)).IsTrue();

    /// <summary>Verifies NavBarVisible keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavBarVisible_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.NavBarVisible = value,
            static owner => owner.NavBarVisible)).IsTrue();

    /// <summary>Verifies Title keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Text,
            static (owner, value) => owner.Title = value,
            static owner => owner.Title)).IsTrue();

    /// <summary>Verifies TitleLogo keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleLogo_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            ObjectValues.Pictures.Null(),
            static (owner, value) => owner.TitleLogo = value,
            static owner => owner.TitleLogo)).IsTrue();

    /// <summary>Verifies TitleLogoData keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleLogoData_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            ObjectValues.Shapes.Null(),
            static (owner, value) => owner.TitleLogoData = value,
            static owner => owner.TitleLogoData)).IsTrue();

    /// <summary>Verifies TitleMargin keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleMargin_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            UiValues.Margin,
            static (owner, value) => owner.TitleMargin = value,
            static owner => owner.TitleMargin)).IsTrue();

    /// <summary>Verifies Width keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Width_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ModernWindow(),
            Gen.Int[SmallestSide, LargestSide].Select(static side => (double)side),
            static (owner, value) => owner.Width = value,
            static owner => owner.Width)).IsTrue();
}
