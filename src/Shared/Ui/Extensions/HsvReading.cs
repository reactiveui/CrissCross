// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>A color as hue, saturation and brightness.</summary>
/// <param name="Hue">The hue angle in degrees.</param>
/// <param name="Saturation">The saturation percentage.</param>
/// <param name="Value">The brightness percentage.</param>
[System.Diagnostics.DebuggerDisplay("H {Hue}, S {Saturation}, V {Value}")]
public readonly record struct HsvReading(float Hue, float Saturation, float Value);
