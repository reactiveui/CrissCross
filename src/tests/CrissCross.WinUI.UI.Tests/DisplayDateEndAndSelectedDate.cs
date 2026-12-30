// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>SelectedDateStaysInTheRange</c> and the tests like it compare: display date end and selected date.</summary>
/// <param name="DisplayDateEnd">The display date end.</param>
/// <param name="SelectedDate">The selected date.</param>
[System.Diagnostics.DebuggerDisplay("DisplayDateEndAndSelectedDate: {ToString(),nq}")]
internal readonly record struct DisplayDateEndAndSelectedDate(DateTimeOffset DisplayDateEnd, DateTimeOffset SelectedDate);
