// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>ColorSpaceHelperPropertyTests</c> and the tests like it compare: hue, saturation and level.</summary>
/// <param name="Hue">The hue.</param>
/// <param name="Saturation">The saturation.</param>
/// <param name="Level">The level.</param>
[System.Diagnostics.DebuggerDisplay("HueSaturationAndLevel: {ToString(),nq}")]
internal readonly record struct HueSaturationAndLevel(double Hue, double Saturation, double Level);
