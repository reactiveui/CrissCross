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
using Size = Windows.Foundation.Size;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using SpacingMode = CrissCross.Reactive.WinUI.UI.Controls.SpacingMode;
using VirtualizingWrapPanel = CrissCross.Reactive.WinUI.UI.Controls.VirtualizingWrapPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using SpacingMode = CrissCross.WinUI.UI.Controls.SpacingMode;
using VirtualizingWrapPanel = CrissCross.WinUI.UI.Controls.VirtualizingWrapPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="VirtualizingWrapPanel"/>.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new VirtualizingWrapPanel(),
                SettingCheck.Of<VirtualizingWrapPanel, SpacingMode>(
                    nameof(VirtualizingWrapPanel.SpacingMode),
                    Gen.Enum<SpacingMode>(),
                    static (owner, value) => owner.SpacingMode = value,
                    static owner => owner.SpacingMode),
                SettingCheck.Of<VirtualizingWrapPanel, SpacingMode>(
                    nameof(VirtualizingWrapPanel.SpacingMode),
                    Gen.Enum<SpacingMode>(),
                    static (owner, value) => owner.SetValue(VirtualizingWrapPanel.SpacingModeProperty, value),
                    static owner => owner.SpacingMode),
                SettingCheck.Of<VirtualizingWrapPanel, Orientation>(
                    nameof(VirtualizingWrapPanel.Orientation),
                    Gen.Enum<Orientation>(),
                    static (owner, value) => owner.Orientation = value,
                    static owner => owner.Orientation),
                SettingCheck.Of<VirtualizingWrapPanel, Orientation>(
                    nameof(VirtualizingWrapPanel.Orientation),
                    Gen.Enum<Orientation>(),
                    static (owner, value) => owner.SetValue(VirtualizingWrapPanel.OrientationProperty, value),
                    static owner => owner.Orientation),
                SettingCheck.Of<VirtualizingWrapPanel, Size>(
                    nameof(VirtualizingWrapPanel.ItemSize),
                    Gen.Select(ValidValues.Length, ValidValues.Length, static (width, height) => new Size(width, height)),
                    static (owner, value) => owner.ItemSize = value,
                    static owner => owner.ItemSize),
                SettingCheck.Of<VirtualizingWrapPanel, Size>(
                    nameof(VirtualizingWrapPanel.ItemSize),
                    Gen.Select(ValidValues.Length, ValidValues.Length, static (width, height) => new Size(width, height)),
                    static (owner, value) => owner.SetValue(VirtualizingWrapPanel.ItemSizeProperty, value),
                    static owner => owner.ItemSize),
                SettingCheck.Of<VirtualizingWrapPanel, bool>(
                    nameof(VirtualizingWrapPanel.StretchItems),
                    Gen.Bool,
                    static (owner, value) => owner.StretchItems = value,
                    static owner => owner.StretchItems),
                SettingCheck.Of<VirtualizingWrapPanel, bool>(
                    nameof(VirtualizingWrapPanel.StretchItems),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(VirtualizingWrapPanel.StretchItemsProperty, value),
                    static owner => owner.StretchItems)) > 0)).IsTrue();
}
