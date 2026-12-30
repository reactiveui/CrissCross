// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.UIExtensions;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.UIExtensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>PreviewColorSlider</c>.</summary>
public sealed partial class PreviewColorSliderPropertyTests
{
    /// <summary>The wheel movement of one notch.</summary>
    private const int Notch = 120;

    /// <summary>Verifies the wheel moves the value by whole steps inside the range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wheel_MovesByTheSmallChange() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeSlider(),
            Gen.Select(Gen.Int[0, byte.MaxValue], Gen.Int[1, 20], Gen.Int[-3, 3], Drawn.Of),
            static (slider, input) =>
            {
                var (start, step, notches) = input;
                slider.SmallChangeBindable = step;
                slider.Value = start;
                var args = new MouseWheelEventArgs(Mouse.PrimaryDevice, 0, notches * Notch) { RoutedEvent = UIElement.PreviewMouseWheelEvent };
                slider.RaiseEvent(args);
                return args.Handled && DoubleComparison.AreClose(slider.SmallChange, step)
                    && DoubleComparison.AreClose(slider.Value, Math.Clamp(start + (step * notches), 0, byte.MaxValue));
            })).IsTrue();

    /// <summary>Verifies the gradient is built at the end of initialization and on a new color state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Background_FollowsTheColorState()
    {
        var slider = new ProbeSlider();
        slider.BeginInit();
        slider.EndInit();
        var first = slider.Generated == 1 && slider.Background is LinearGradientBrush brush
            && ReferenceEquals(brush.GradientStops, slider.BackgroundGradient);
        var state = slider.CurrentColorState;
        state.RGB_R = 1;
        slider.CurrentColorState = state;
        var again = slider.Generated == 1 + 1 && DoubleComparison.AreClose(slider.CurrentColorState.RGB_R, state.RGB_R);
        slider.Replace([new GradientStop(Colors.Red, 0), new GradientStop(Colors.Blue, 1)]);
        slider.Replace([new GradientStop(Colors.Green, 0)]);
        await Assert.That(first && again && slider.BackgroundGradient.Count == 1
            && DoubleComparison.AreClose(slider.Minimum, 0)
            && DoubleComparison.AreClose(slider.Maximum, byte.MaxValue)).IsTrue();
    }

    /// <summary>Verifies the cap brushes announce a change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CapColors_AreAnnounced() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeSlider(),
            UiValues.AnyColor,
            static (slider, color) =>
            {
                List<string?> names = [];
                System.ComponentModel.PropertyChangedEventHandler handler = (_, args) => names.Add(args.PropertyName);
                slider.PropertyChanged += handler;
                var left = new SolidColorBrush(color);
                var right = new SolidColorBrush(color);
                slider.LeftCapColor = left;
                slider.RightCapColor = right;
                slider.PropertyChanged -= handler;
                return ReferenceEquals(slider.LeftCapColor, left) && ReferenceEquals(slider.RightCapColor, right)
                    && names.Count == 1 + 1 && names[0] == nameof(PreviewColorSlider.LeftCapColor)
                    && names[1] == nameof(PreviewColorSlider.RightCapColor);
            })).IsTrue();

    /// <summary>A preview color slider tells listeners when its cap colors change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CapColors_AreReportedToListeners()
    {
        var slider = new HsvColorSlider { SliderHsvType = "H" };
        List<string?> changed = [];
        slider.PropertyChanged += (_, args) => changed.Add(args.PropertyName);
        slider.LeftCapColor = System.Windows.Media.Brushes.Red.CloneCurrentValue();
        slider.RightCapColor = System.Windows.Media.Brushes.Blue.CloneCurrentValue();
        await Assert.That(slider.SmallChangeBindable >= 0 && changed.Count == 1 + 1).IsTrue();
    }

    /// <summary>Color sliders tell nobody when nobody listens.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CapColors_AreAcceptedWithoutAListener()
    {
        var slider = new HsvColorSlider();
        var red = new SolidColorBrush(Colors.Red);
        slider.LeftCapColor = red;
        slider.RightCapColor = red;
        await Assert.That(ReferenceEquals(slider.LeftCapColor, red) && slider.SmallChangeBindable > 0).IsTrue();
    }

    /// <summary>A slider that counts how often its background is built.</summary>
    [DebuggerDisplay("ProbeSlider: {Value}")]
    private sealed class ProbeSlider : PreviewColorSlider
    {
        /// <summary>Gets the number of backgrounds built.</summary>
        internal int Generated { get; private set; }

        /// <summary>Replaces the gradient.</summary>
        /// <param name="stops">The stops.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Replace(IEnumerable<GradientStop> stops) => SetBackgroundGradient(stops);

        /// <inheritdoc/>
        protected override void GenerateBackground() => Generated++;
    }
}
