// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using ColorDisplay = CrissCross.Reactive.WinUI.UI.ColorDisplay;
using ColorState = CrissCross.Reactive.WinUI.UI.ColorState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ColorDisplay = CrissCross.WinUI.UI.ColorDisplay;
using ColorState = CrissCross.WinUI.UI.ColorState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ColorDisplay</c>.</summary>
public sealed partial class ColorDisplayPropertyTests
{
    /// <summary>Each click of the swap button exchanges the two colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SwapButton_Click_ExchangesTheColors() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeDisplay(),
            Gen.Select(Gen.Double.Unit, Gen.Double.Unit, Gen.Int[1, 4], Drawn.Of),
            static (display, input) =>
            {
                var (red, green, clicks) = input;
                var first = default(ColorState);
                first.SetARGB(1D, red, 0D, 0D);
                var second = default(ColorState);
                second.SetARGB(1D, 0D, green, 0D);
                display.ColorState = first;
                display.SecondColorState = second;
                for (var index = 0; index < clicks; index++)
                {
                    display.Swap();
                }

                var swapped = (clicks & 1) == 1;
                return display.ColorState == (swapped ? second : first) && display.SecondColorState == (swapped ? first : second);
            })).IsTrue();

    /// <summary>The template shows the hint swatch exactly while the hint color is in use.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnUseHintColorChanged_GoesToTheMatchingVisualState() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Bool.Array[1, 6],
            static (panel, settings) =>
            {
                var display = new ColorDisplay();
                _ = ShownSamples.Place(panel, display);
                foreach (var use in settings)
                {
                    display.UseHintColor = use;
                }

                var root = (FrameworkElement)VisualTreeHelper.GetChild(display, 0);
                var expected = settings[^1] ? "HintVisible" : "HintHidden";
                foreach (var group in VisualStateManager.GetVisualStateGroups(root))
                {
                    if (group.CurrentState?.Name is "HintVisible" or "HintHidden")
                    {
                        return group.CurrentState.Name == expected;
                    }
                }

                // No state has been entered while the hint color was never switched.
                return !settings.AsSpan().Contains(true);
            })).IsTrue();

    /// <summary>Exposes the protected click handler.</summary>
    private sealed class ProbeDisplay : ColorDisplay
    {
        /// <summary>Clicks the swap button.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Swap() => SwapButton_Click(this, new());
    }
}
