// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>One tick of a gauge dial.</summary>
/// <param name="Angle">Where it is, in degrees.</param>
/// <param name="IsMajor">Whether it is a major tick, which has a label.</param>
/// <param name="Value">The reading a major tick stands for, or zero for a minor one.</param>
internal readonly record struct GaugeTick(double Angle, bool IsMajor, double Value);
