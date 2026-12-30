// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using Flyout = CrissCross.Reactive.WinUI.UI.Controls.Flyout;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Flyout = CrissCross.WinUI.UI.Controls.Flyout;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Flyout"/>.</summary>
public sealed partial class FlyoutPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Flyout(),
                SettingCheck.Of<Flyout, bool>(nameof(Flyout.IsOpen), Gen.Bool, static (owner, value) => owner.IsOpen = value, static owner => owner.IsOpen),
                SettingCheck.Of<Flyout, bool>(nameof(Flyout.IsOpen), Gen.Bool, static (owner, value) => owner.SetValue(Flyout.IsOpenProperty, value), static owner => owner.IsOpen),
                SettingCheck.Of<Flyout, PlacementMode>(
                    nameof(Flyout.Placement),
                    Gen.Enum<PlacementMode>(),
                    static (owner, value) => owner.Placement = value,
                    static owner => owner.Placement),
                SettingCheck.Of<Flyout, PlacementMode>(
                    nameof(Flyout.Placement),
                    Gen.Enum<PlacementMode>(),
                    static (owner, value) => owner.SetValue(Flyout.PlacementProperty, value),
                    static owner => owner.Placement)) > 0)).IsTrue();
}
