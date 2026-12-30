// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ReactiveSourcesSetIsXAxisDateTime</c> and the tests like it compare: dates and is xaxis date time.</summary>
/// <param name="Dates">The dates.</param>
/// <param name="IsXAxisDateTime">The is xaxis date time.</param>
[System.Diagnostics.DebuggerDisplay("DatesAndIsXAxisDateTime: {ToString(),nq}")]
internal readonly record struct DatesAndIsXAxisDateTime(bool Dates, bool IsXAxisDateTime);
