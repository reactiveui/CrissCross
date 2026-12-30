// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>SignalUsesItsScaleSettings</c> and the tests like it compare: auto scale and manual scale.</summary>
/// <param name="AutoScale">The auto scale.</param>
/// <param name="ManualScale">The manual scale.</param>
[System.Diagnostics.DebuggerDisplay("AutoScaleAndManualScale: {ToString(),nq}")]
internal readonly record struct AutoScaleAndManualScale(bool AutoScale, bool ManualScale);
