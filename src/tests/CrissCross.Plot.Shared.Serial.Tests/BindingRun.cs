// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>AnyNames_DrawNoMoreThanTheLimit</c> and the tests like it compare: one run of updates through a binding.</summary>
/// <param name="Sent">The series and validity of each update.</param>
/// <param name="Limit">The series limit.</param>
/// <param name="Mode">The error mode.</param>
/// <param name="AsDefault">Whether the options are the default of every binding.</param>
[System.Diagnostics.DebuggerDisplay("BindingRun: {ToString(),nq}")]
internal readonly record struct BindingRun(NameAndIsValid[] Sent, int Limit, ReactivePlotErrorMode Mode, bool AsDefault);
