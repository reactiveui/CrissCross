// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ScatterWithTooFewValuesKeepsItsPoints</c> and the tests like it compare: refused and is kept.</summary>
/// <param name="Refused">The refused.</param>
/// <param name="IsKept">The is kept.</param>
[System.Diagnostics.DebuggerDisplay("ScatterWithTooFewValuesKeepsItsPointsRefusedAndIsKept: {ToString(),nq}")]
internal readonly record struct ScatterWithTooFewValuesKeepsItsPointsRefusedAndIsKept(bool Refused, bool IsKept);
