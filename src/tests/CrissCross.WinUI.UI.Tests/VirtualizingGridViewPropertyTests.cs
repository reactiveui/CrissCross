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
using VirtualizingGridView = CrissCross.Reactive.WinUI.UI.Controls.VirtualizingGridView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using VirtualizingGridView = CrissCross.WinUI.UI.Controls.VirtualizingGridView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="VirtualizingGridView"/>.</summary>
public sealed partial class VirtualizingGridViewPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new VirtualizingGridView(),
                SettingCheck.Of<VirtualizingGridView, Orientation>(
                    nameof(VirtualizingGridView.Orientation),
                    Gen.Enum<Orientation>(),
                    static (owner, value) => owner.Orientation = value,
                    static owner => owner.Orientation),
                SettingCheck.Of<VirtualizingGridView, Orientation>(
                    nameof(VirtualizingGridView.Orientation),
                    Gen.Enum<Orientation>(),
                    static (owner, value) => owner.SetValue(VirtualizingGridView.OrientationProperty, value),
                    static owner => owner.Orientation),
                SettingCheck.Of<VirtualizingGridView, bool>(
                    nameof(VirtualizingGridView.StretchItems),
                    Gen.Bool,
                    static (owner, value) => owner.StretchItems = value,
                    static owner => owner.StretchItems),
                SettingCheck.Of<VirtualizingGridView, bool>(
                    nameof(VirtualizingGridView.StretchItems),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(VirtualizingGridView.StretchItemsProperty, value),
                    static owner => owner.StretchItems)) > 0)).IsTrue();
}
