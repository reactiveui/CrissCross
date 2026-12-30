// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The range and value of a scroll bar.</summary>
/// <param name="Minimum">The minimum.</param>
/// <param name="Maximum">The maximum.</param>
/// <param name="Value">The value.</param>
[System.Diagnostics.DebuggerDisplay("RangeValues: {ToString(),nq}")]
internal readonly record struct RangeValues(double Minimum, double Maximum, double Value);
