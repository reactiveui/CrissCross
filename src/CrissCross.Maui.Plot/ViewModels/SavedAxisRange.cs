// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>The limits an axis had before it was scaled.</summary>
/// <param name="Axis">The axis.</param>
/// <param name="Min">The lower limit.</param>
/// <param name="Max">The upper limit.</param>
[System.Diagnostics.DebuggerDisplay("SavedAxisRange: {ToString(),nq}")]
internal readonly record struct SavedAxisRange(IAxis Axis, double Min, double Max);
