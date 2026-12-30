// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>ColorState</c>.</summary>
public sealed partial class ColorStatePropertyTests
{
    /// <summary>Verifies the colors can be set before initialization, stay in step and can be swapped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DualPicker_KeepsColorsAndChannelsInStep()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(UiValues.AnyColor, UiValues.AnyColor, UiValues.AnyColor, Gen.Bool, Drawn.Of).Sample(
                static (main, second, hint, initialized) =>
                {
                    var picker = new ProbePicker();
                    if (initialized)
                    {
                        picker.BeginInit();
                        picker.EndInit();
                    }

                    picker.SelectedColor = main;
                    picker.SecondaryColor = second;
                    picker.HintColor = hint;
                    var channels = Matches(picker.Color, main) && Matches(picker.SecondColor, second)
                        && Matches(picker.HintNotifyableColor, hint);
                    var mainState = picker.ColorState;
                    var secondState = picker.SecondColorState;
                    picker.SwapColors();
                    var swapped = picker.ColorState.Equals(secondState) && picker.SecondColorState.Equals(mainState);
                    picker.SetMainColorFromHintColor();
                    picker.Initialize();
                    return channels && swapped && picker.ColorState.Equals(picker.HintColorState);
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>Checks the channels hold a color.</summary>
    /// <param name="channels">The channels.</param>
    /// <param name="color">The color.</param>
    /// <returns>True when every channel matches.</returns>
    private static bool Matches(NotifyableColor channels, Color color) =>
        DoubleComparison.AreClose(channels.A, color.A) && DoubleComparison.AreClose(channels.RGB_R, color.R)
            && DoubleComparison.AreClose(channels.RGB_G, color.G) && DoubleComparison.AreClose(channels.RGB_B, color.B);

    /// <summary>A picker that can be initialized again.</summary>
    [DebuggerDisplay("ProbePicker: {SelectedColor}")]
    private sealed class ProbePicker : DualPickerControlBase
    {
        /// <summary>Reports initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized(EventArgs.Empty);
    }
}
