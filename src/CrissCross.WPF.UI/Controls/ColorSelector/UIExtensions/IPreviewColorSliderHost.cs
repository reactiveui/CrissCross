// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <summary>What <see cref="ColorPreviewSliders"/> needs from a slider.</summary>
internal interface IPreviewColorSliderHost : IPreviewColorSlider
{
    /// <summary>Updates the end colors and gradient stops to preview the slider's component range.</summary>
    void GenerateBackground();
}
