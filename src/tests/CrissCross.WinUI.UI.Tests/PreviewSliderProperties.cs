// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The dependency properties of one preview slider.</summary>
/// <param name="CurrentColorState">The property of the colour.</param>
/// <param name="LeftCapColor">The property of the left cap.</param>
/// <param name="RightCapColor">The property of the right cap.</param>
internal sealed record PreviewSliderProperties(DependencyProperty CurrentColorState, DependencyProperty LeftCapColor, DependencyProperty RightCapColor);
