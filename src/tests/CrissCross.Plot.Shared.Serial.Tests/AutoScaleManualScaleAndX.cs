// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>CrosshairUsesItsScaleSettings</c> and the tests like it compare: auto scale, manual scale and x.</summary>
/// <param name="AutoScale">The auto scale.</param>
/// <param name="ManualScale">The manual scale.</param>
/// <param name="X">The x.</param>
[System.Diagnostics.DebuggerDisplay("AutoScaleManualScaleAndX: {ToString(),nq}")]
internal readonly record struct AutoScaleManualScaleAndX(bool AutoScale, bool ManualScale, double X);
