// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>Verifies BottomContent keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BottomContent_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Content.Null(),
            static (owner, value) => owner.BottomContent = value,
            static owner => owner.BottomContent)).IsTrue();

    /// <summary>Verifies LeftContent keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeftContent_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Content.Null(),
            static (owner, value) => owner.LeftContent = value,
            static owner => owner.LeftContent)).IsTrue();

    /// <summary>Verifies NavigateBackIsEnabled keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBackIsEnabled_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Flag.Nullable(),
            static (owner, value) => owner.NavigateBackIsEnabled = value,
            static owner => owner.NavigateBackIsEnabled)).IsTrue();

    /// <summary>Verifies RightContent keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RightContent_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Content.Null(),
            static (owner, value) => owner.RightContent = value,
            static owner => owner.RightContent)).IsTrue();

    /// <summary>Verifies ShowClose keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowClose_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Flag,
            static (owner, value) => owner.ShowClose = value,
            static owner => owner.ShowClose)).IsTrue();

    /// <summary>Verifies ShowHelp keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowHelp_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Flag,
            static (owner, value) => owner.ShowHelp = value,
            static owner => owner.ShowHelp)).IsTrue();

    /// <summary>Verifies ShowMaximize keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowMaximize_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Flag,
            static (owner, value) => owner.ShowMaximize = value,
            static owner => owner.ShowMaximize)).IsTrue();

    /// <summary>Verifies ShowMinimize keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowMinimize_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Flag,
            static (owner, value) => owner.ShowMinimize = value,
            static owner => owner.ShowMinimize)).IsTrue();

    /// <summary>Verifies TitleContent keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleContent_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Content.Null(),
            static (owner, value) => owner.TitleContent = value,
            static owner => owner.TitleContent)).IsTrue();

    /// <summary>Verifies TitleHeader keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleHeader_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Content.Null(),
            static (owner, value) => owner.TitleHeader = value,
            static owner => owner.TitleHeader)).IsTrue();

    /// <summary>Verifies TitleIcon keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleIcon_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            ObjectValues.Pictures.Null(),
            static (owner, value) => owner.TitleIcon = value,
            static owner => owner.TitleIcon)).IsTrue();

    /// <summary>Verifies TopContent keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TopContent_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FluentNavigationWindow(),
            UiValues.Content.Null(),
            static (owner, value) => owner.TopContent = value,
            static owner => owner.TopContent)).IsTrue();
}
