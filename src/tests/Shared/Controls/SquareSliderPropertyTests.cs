// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>SquareSlider</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class SquareSliderPropertyTests
#else
public sealed partial class SquareSliderPropertyTests
#endif
{
    /// <summary>Verifies Hue keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hue_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SquareSlider(),
            SquareSlider.HueProperty,
            UiValues.Number,
            static (owner, value) => owner.Hue = value,
            static owner => owner.Hue)).IsTrue();

    /// <summary>Verifies HeadX keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeadX_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SquareSlider(),
            SquareSlider.HeadXProperty,
            UiValues.Number,
            static (owner, value) => owner.HeadX = value,
            static owner => owner.HeadX)).IsTrue();

    /// <summary>Verifies HeadY keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeadY_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SquareSlider(),
            SquareSlider.HeadYProperty,
            UiValues.Number,
            static (owner, value) => owner.HeadY = value,
            static owner => owner.HeadY)).IsTrue();

    /// <summary>Verifies PickerType keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickerType_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SquareSlider(),
            SquareSlider.PickerTypeProperty,
            Gen.Enum<PickerType>(),
            static (owner, value) => owner.PickerType = value,
            static owner => owner.PickerType)).IsTrue();

    /// <summary>Verifies RangeX keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeX_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new SquareSlider(),
            UiValues.Number,
            static (owner, value) => owner.RangeX = value,
            static owner => owner.RangeX)).IsTrue();

    /// <summary>Verifies RangeY keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeY_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new SquareSlider(),
            UiValues.Number,
            static (owner, value) => owner.RangeY = value,
            static owner => owner.RangeY)).IsTrue();

    /// <summary>Verifies writing one range never changes the other, over any order of writes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ranges_AreKeptApartOverAnyOrderOfWrites() =>
        await Assert.That(await UiProperty.Sample(
            static () => new SquareSlider(),
            Gen.Select(Gen.Bool, UiValues.Number, Drawn.Of).Array,
            static (owner, writes) =>
            {
                var x = owner.RangeX;
                var y = owner.RangeY;
                foreach (var (horizontal, value) in writes)
                {
                    if (horizontal)
                    {
                        x = value;
                        owner.RangeX = value;
                    }
                    else
                    {
                        y = value;
                        owner.RangeY = value;
                    }

                    if (!EqualityComparer<double>.Default.Equals(owner.RangeX, x) || !EqualityComparer<double>.Default.Equals(owner.RangeY, y))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>A square slider goes back to the first color space.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickerType_CanBeSwitchedBackAndForth()
    {
        var slider = new SquareSlider { PickerType = PickerType.HSL };
        slider.PickerType = PickerType.HSV;
        slider.PickerType = PickerType.HSL;
        slider.PickerType = PickerType.HSV;
        await Assert.That(slider.PickerType == PickerType.HSV).IsTrue();
    }
}
