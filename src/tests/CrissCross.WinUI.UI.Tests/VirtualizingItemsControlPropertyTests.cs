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
using VirtualizationCacheLengthUnit = CrissCross.Reactive.WinUI.UI.Controls.VirtualizationCacheLengthUnit;
using VirtualizingItemsControl = CrissCross.Reactive.WinUI.UI.Controls.VirtualizingItemsControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using VirtualizationCacheLengthUnit = CrissCross.WinUI.UI.Controls.VirtualizationCacheLengthUnit;
using VirtualizingItemsControl = CrissCross.WinUI.UI.Controls.VirtualizingItemsControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="VirtualizingItemsControl"/>.</summary>
public sealed partial class VirtualizingItemsControlPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new VirtualizingItemsControl(),
                SettingCheck.Of<VirtualizingItemsControl, VirtualizationCacheLengthUnit>(
                    nameof(VirtualizingItemsControl.CacheLengthUnit),
                    Gen.Enum<VirtualizationCacheLengthUnit>(),
                    static (owner, value) => owner.CacheLengthUnit = value,
                    static owner => owner.CacheLengthUnit),
                SettingCheck.Of<VirtualizingItemsControl, VirtualizationCacheLengthUnit>(
                    nameof(VirtualizingItemsControl.CacheLengthUnit),
                    Gen.Enum<VirtualizationCacheLengthUnit>(),
                    static (owner, value) => owner.SetValue(VirtualizingItemsControl.CacheLengthUnitProperty, value),
                    static owner => owner.CacheLengthUnit)) > 0)).IsTrue();
}
