// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>TrackRestoresTheSavedValues</c> and the tests like it compare: width, count and day.</summary>
/// <param name="Width">The width.</param>
/// <param name="Count">The count.</param>
/// <param name="Day">The day.</param>
[System.Diagnostics.DebuggerDisplay("WidthCountAndDay: {ToString(),nq}")]
internal readonly record struct WidthCountAndDay(double Width, int Count, DayOfWeek Day);
