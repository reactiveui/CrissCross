// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>VirtualizingItemsControl</c>.</summary>
public sealed class VirtualizingItemsControlPropertyTests
{
    /// <summary>Verifies initialization applies the unit, one page of cache and grouping virtualization.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_AppliesTheCacheSettings() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ExposedItemsControl(),
            Gen.Enum<VirtualizationCacheLengthUnit>(),
            static (control, unit) =>
            {
                control.CacheLengthUnit = unit;
                control.ExposedOnInitialized();
                return VirtualizingPanel.GetCacheLengthUnit(control) == unit
                    && VirtualizingPanel.GetCacheLength(control) == new VirtualizationCacheLength(1)
                    && VirtualizingPanel.GetIsVirtualizingWhenGrouping(control);
            })).IsTrue();

    /// <summary>Verifies the panel setting follows the unit, however the property was set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CacheLengthUnit_ReachesThePanelSetting() =>
        await Assert.That(await UiProperty.Sample(
            static () => new VirtualizingItemsControl(),
            Gen.Select(Gen.Enum<VirtualizationCacheLengthUnit>(), Gen.Bool, Drawn.Of),
            static (control, input) =>
            {
                var (unit, throughTheProperty) = input;
                if (throughTheProperty)
                {
                    control.CacheLengthUnit = unit;
                }
                else
                {
                    control.SetValue(VirtualizingItemsControl.CacheLengthUnitProperty, unit);
                }

                return VirtualizingPanel.GetCacheLengthUnit(control) == unit && control.CacheLengthUnit == unit;
            })).IsTrue();

    /// <summary>Verifies the panel setting agrees with the unit before the control is initialized.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewControl_HasTheSameUnitOnThePanel()
    {
        var control = new VirtualizingItemsControl();
        await Assert.That(VirtualizingPanel.GetCacheLengthUnit(control) == control.CacheLengthUnit).IsTrue();
    }
}
