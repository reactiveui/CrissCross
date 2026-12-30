// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using ColorState = CrissCross.Reactive.WinUI.UI.ColorState;
using HslColorSlider = CrissCross.Reactive.WinUI.UI.UIExtensions.HslColorSlider;
using PreviewColorSlider = CrissCross.Reactive.WinUI.UI.UIExtensions.PreviewColorSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ColorState = CrissCross.WinUI.UI.ColorState;
using HslColorSlider = CrissCross.WinUI.UI.UIExtensions.HslColorSlider;
using PreviewColorSlider = CrissCross.WinUI.UI.UIExtensions.PreviewColorSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>PreviewColorSlider</c>.</summary>
public sealed partial class PreviewColorSliderPropertyTests
{
    /// <summary>The width of a shown slider.</summary>
    private const double SliderWidth = 200D;

    /// <summary>The largest rounding of an offset between zero and one.</summary>
    private const double SinglePrecision = 1E-6;

    /// <summary>The color state is kept in its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentColorStateProperty_HoldsTheState() =>
        await Assert.That(await UiProperty.Sample(
                    static () => new HslColorSlider(),
                    Gen.Select(
                        Gen.Double.Unit,
                        Gen.Double.Unit,
                        Gen.Double.Unit,
                        Gen.Double.Unit,
                        static (firstNumber, secondNumber, thirdNumber, fourthNumber) => new ArgbChannels(firstNumber, secondNumber, thirdNumber, fourthNumber)),
                    static (slider, argb) =>
            {
                var state = default(ColorState);
                state.SetARGB(argb.Alpha, argb.Red, argb.Green, argb.Blue);
                slider.CurrentColorState = state;
                return Equals(slider.GetValue(HslColorSlider.CurrentColorStateProperty), state);
            })).IsTrue();

    /// <summary>The background holds exactly the stops it was last given, in their order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetBackgroundGradient_ReplacesTheStops() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeSlider(),
            Gen.Double.Unit.Array[0, 6],
            static (slider, offsets) =>
            {
                var stops = Array.ConvertAll(offsets, static offset => new GradientStop { Offset = offset });
                slider.Fill(stops);
                if (slider.BackgroundGradient.Count != offsets.Length)
                {
                    return false;
                }

                for (var index = 0; index < offsets.Length; index++)
                {
                    // WinUI keeps an offset in single precision.
                    if (Math.Abs(slider.BackgroundGradient[index].Offset - offsets[index]) > SinglePrecision)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Every color change and the template draw the background again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorStateChangedCallback_DrawsTheBackgroundAgain() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Int[1, 4],
            static (panel, changes) =>
            {
                var slider = new ProbeSlider { Width = SliderWidth };
                var made = slider.Drawn;
                _ = ShownSamples.Place(panel, slider);
                var shown = slider.Drawn;
                for (var index = 0; index < changes; index++)
                {
                    slider.Change();
                }

                return shown > made && slider.Drawn == shown + changes;
            })).IsTrue();

    /// <summary>Each new cap color is announced under the name of its property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyChanged_NamesTheCapThatChanged() =>
        await Assert.That(await UiProperty.Sample(
            static () => new HslColorSlider(),
            Gen.Bool.Array[1, 6],
            static (slider, caps) =>
            {
                List<string?> names = [];
                System.ComponentModel.PropertyChangedEventHandler handler = (_, args) => names.Add(args.PropertyName);
                slider.PropertyChanged += handler;
                foreach (var left in caps)
                {
                    if (left)
                    {
                        slider.LeftCapColor = new();
                    }
                    else
                    {
                        slider.RightCapColor = new();
                    }
                }

                slider.PropertyChanged -= handler;
                var expected = Array.ConvertAll(caps, static left => left ? "LeftCapColor" : "RightCapColor");
                return names.ToArray().AsSpan().SequenceEqual(expected);
            })).IsTrue();

    /// <summary>A color slider that counts the backgrounds it is asked to draw.</summary>
    private sealed class ProbeSlider : PreviewColorSlider
    {
        /// <summary>Gets the number of backgrounds drawn.</summary>
        internal int Drawn { get; private set; }

        /// <summary>Raises the change of the color state.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Change() => ColorStateChangedCallback(this, null!);

        /// <summary>Fills the background.</summary>
        /// <param name="stops">The stops.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Fill(IEnumerable<GradientStop> stops) => SetBackgroundGradient(stops);

        /// <inheritdoc/>
        protected override void GenerateBackground() => Drawn++;
    }
}
