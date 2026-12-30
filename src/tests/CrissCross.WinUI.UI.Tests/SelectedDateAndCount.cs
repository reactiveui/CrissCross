// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>SelectedDateShowsInsideTheRange</c> and the tests like it compare: selected date and count.</summary>
/// <param name="SelectedDate">The selected date.</param>
/// <param name="Count">The count.</param>
[System.Diagnostics.DebuggerDisplay("SelectedDateAndCount: {ToString(),nq}")]
internal readonly record struct SelectedDateAndCount(DateTimeOffset? SelectedDate, int Count);
