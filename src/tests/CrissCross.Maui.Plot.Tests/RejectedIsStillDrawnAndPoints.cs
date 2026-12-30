// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>InsertDataRejectsAShortYList</c> and the tests like it compare: rejected, is still drawn and points.</summary>
/// <param name="Rejected">The rejected.</param>
/// <param name="IsStillDrawn">The is still drawn.</param>
/// <param name="Points">The points.</param>
[System.Diagnostics.DebuggerDisplay("RejectedIsStillDrawnAndPoints: {ToString(),nq}")]
internal readonly record struct RejectedIsStillDrawnAndPoints(int Rejected, bool IsStillDrawn, Coordinates[] Points);
