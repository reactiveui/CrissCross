// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>UnusableDataIsIgnored</c> and the tests like it compare: is unscaled and points.</summary>
/// <param name="IsUnscaled">The is unscaled.</param>
/// <param name="Points">The points.</param>
[System.Diagnostics.DebuggerDisplay("IsUnscaledAndPoints: {ToString(),nq}")]
internal readonly record struct IsUnscaledAndPoints(bool IsUnscaled, Coordinates[] Points);
