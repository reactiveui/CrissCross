// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>BindAreaBaselineUpdatesRenderedFill</c> and the tests like it compare: default fill, fill y, fill yvalue and disabled.</summary>
/// <param name="DefaultFill">The default fill.</param>
/// <param name="FillY">The fill y.</param>
/// <param name="FillYValue">The fill yvalue.</param>
/// <param name="Disabled">The disabled.</param>
[System.Diagnostics.DebuggerDisplay("BindAreaBaselineUpdatesRenderedFillDefaultFillObservationSecond: {ToString(),nq}")]
internal readonly record struct BindAreaBaselineUpdatesRenderedFillDefaultFillObservationSecond(bool DefaultFill, bool FillY, double FillYValue, bool Disabled);
