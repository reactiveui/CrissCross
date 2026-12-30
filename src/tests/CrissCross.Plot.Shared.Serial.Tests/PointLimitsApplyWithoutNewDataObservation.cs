// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>PointLimitsApplyWithoutNewData</c> and the tests like it compare: all, limited, lifted and own.</summary>
/// <param name="All">The all.</param>
/// <param name="Limited">The limited.</param>
/// <param name="Lifted">The lifted.</param>
/// <param name="Own">The own.</param>
[System.Diagnostics.DebuggerDisplay("PointLimitsApplyWithoutNewDataObservation: {ToString(),nq}")]
internal readonly record struct PointLimitsApplyWithoutNewDataObservation(int All, int Limited, int Lifted, int Own);
