// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>A point given as whole days after a start date, and its value.</summary>
/// <param name="Day">The days after the start.</param>
/// <param name="Value">The value.</param>
internal readonly record struct DayAndValue(int Day, double Value);
