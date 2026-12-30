// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>BarsFollowTheirSettings</c> and the tests like it compare: convert all result and is visible.</summary>
/// <param name="ConvertAllResult">The convert all result.</param>
/// <param name="IsVisible">The is visible.</param>
[System.Diagnostics.DebuggerDisplay("BarsFollowTheirSettingsObservation: {ToString(),nq}")]
internal readonly record struct BarsFollowTheirSettingsObservation(List<Color> ConvertAllResult, bool IsVisible);
