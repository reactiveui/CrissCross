// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;
using CrissCross.Reactive.WinUI.UI.Hardware;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using AutoSuggestBoxQuerySubmittedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxQuerySubmittedEventArgs;
using AutoSuggestBoxSuggestionChosenEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxSuggestionChosenEventArgs;
using AutoSuggestBoxTextChangedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxTextChangedEventArgs;
using AutoSuggestionBoxTextChangeReason = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestionBoxTextChangeReason;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;
using Frame = Microsoft.UI.Xaml.Controls.Frame;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;
using CrissCross.WinUI.UI.Hardware;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using AutoSuggestBoxQuerySubmittedEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxQuerySubmittedEventArgs;
using AutoSuggestBoxSuggestionChosenEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxSuggestionChosenEventArgs;
using AutoSuggestBoxTextChangedEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxTextChangedEventArgs;
using AutoSuggestionBoxTextChangeReason = CrissCross.WinUI.UI.Controls.AutoSuggestionBoxTextChangeReason;
using Border = CrissCross.WinUI.UI.Controls.Border;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;
using Frame = Microsoft.UI.Xaml.Controls.Frame;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Hardware;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Hardware;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ColorState</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class ColorStatePropertyTests
#else
public sealed partial class ColorStatePropertyTests
#endif
{
    /// <summary>Verifies the color components and state keep every value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorModels_KeepTheirValues()
    {
        var unit = Gen.Double[0, 1];
        Gen.Select(unit, unit, unit, unit, Drawn.Of).Sample(static (first, second, third, alpha) =>
        {
            var rgb = new RgbColorComponents(first, second, third);
            var hsv = new HsvColorComponents(second, third, first);
            var hsl = new HslColorComponents(third, first, second);
            var state = new ColorState(rgb, alpha, hsv, hsl);
            return Same(rgb.Red, first) && Same(rgb.Green, second) && Same(rgb.Blue, third)
                && Same(hsv.Hue, second) && Same(hsv.Saturation, third) && Same(hsv.Value, first)
                && Same(hsl.Hue, third) && Same(hsl.Saturation, first) && Same(hsl.Lightness, second)
                && Same(state.A, alpha) && Same(state.RGB_R, first) && Same(state.RGB_B, third)
                && Same(state.HSV_H, second) && Same(state.HSL_L, second);
        });
        await Task.CompletedTask;
    }

    /// <summary>Compares doubles exactly enough for stored values.</summary>
    /// <param name="first">The first value.</param>
    /// <param name="second">The second value.</param>
    /// <returns>True when they are the same.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Same(double first, double second) => DoubleComparison.AreClose(first, second);
}
