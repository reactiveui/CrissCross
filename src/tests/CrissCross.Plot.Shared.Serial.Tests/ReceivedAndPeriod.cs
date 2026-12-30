// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>StreamerPartlyFullAddsEachValueOnce</c> and the tests like it compare: received and period.</summary>
/// <param name="Received">The received.</param>
/// <param name="Period">The period.</param>
[System.Diagnostics.DebuggerDisplay("ReceivedAndPeriod: {ToString(),nq}")]
internal readonly record struct ReceivedAndPeriod(double[] Received, double Period);
