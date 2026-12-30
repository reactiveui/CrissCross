// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using PreviewColorSlider = CrissCross.Reactive.WinUI.UI.UIExtensions.PreviewColorSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using PreviewColorSlider = CrissCross.WinUI.UI.UIExtensions.PreviewColorSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>PreviewColorSlider</c> treats input without event data.</summary>
public sealed partial class PreviewColorSliderPropertyTests
{
    /// <summary>A wheel turn without event data is refused, whether or not the control is enabled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPointerWheelChanged_WithoutEventData_IsRefused() =>
        await Assert.That(await UiProperty.Sample(
            static () => new WheelProbe(),
            Gen.Bool,
            static (probe, isEnabled) =>
            {
                probe.IsEnabled = isEnabled;
                return probe.Refuses();
            })).IsTrue();

    /// <summary>Sends a wheel turn that has no event data.</summary>
    private sealed class WheelProbe : PreviewColorSlider
    {
        /// <summary>Sends the turn.</summary>
        /// <returns><see langword="true"/> if the slider threw.</returns>
        internal bool Refuses()
        {
            try
            {
                OnPointerWheelChanged(null!);
                return false;
            }
            catch (Exception error) when (error is not OutOfMemoryException)
            {
                return true;
            }
        }

        /// <inheritdoc/>
        protected override void GenerateBackground()
        {
        }
    }
}
