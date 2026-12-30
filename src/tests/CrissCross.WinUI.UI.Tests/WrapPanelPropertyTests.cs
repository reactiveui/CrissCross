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
using WrapPanel = CrissCross.Reactive.WinUI.UI.Controls.WrapPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using WrapPanel = CrissCross.WinUI.UI.Controls.WrapPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="WrapPanel"/>.</summary>
public sealed partial class WrapPanelPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new WrapPanel(),
                SettingCheck.Of<WrapPanel, Orientation>(
                    nameof(WrapPanel.Orientation),
                    Gen.Enum<Orientation>(),
                    static (owner, value) => owner.Orientation = value,
                    static owner => owner.Orientation),
                SettingCheck.Of<WrapPanel, Orientation>(
                    nameof(WrapPanel.Orientation),
                    Gen.Enum<Orientation>(),
                    static (owner, value) => owner.SetValue(WrapPanel.OrientationProperty, value),
                    static owner => owner.Orientation),
                SettingCheck.Of<WrapPanel, double>(
                    nameof(WrapPanel.ItemWidth),
                    ValidValues.Length,
                    static (owner, value) => owner.ItemWidth = value,
                    static owner => owner.ItemWidth),
                SettingCheck.Of<WrapPanel, double>(
                    nameof(WrapPanel.ItemWidth),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(WrapPanel.ItemWidthProperty, value),
                    static owner => owner.ItemWidth),
                SettingCheck.Of<WrapPanel, double>(
                    nameof(WrapPanel.ItemHeight),
                    ValidValues.Length,
                    static (owner, value) => owner.ItemHeight = value,
                    static owner => owner.ItemHeight),
                SettingCheck.Of<WrapPanel, double>(
                    nameof(WrapPanel.ItemHeight),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(WrapPanel.ItemHeightProperty, value),
                    static owner => owner.ItemHeight)) > 0)).IsTrue();
}
