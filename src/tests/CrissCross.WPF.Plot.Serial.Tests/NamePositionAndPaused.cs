// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>Follows</c> and the tests like it compare: name, position and paused.</summary>
/// <param name="Name">The name.</param>
/// <param name="Position">The position.</param>
/// <param name="Paused">The paused.</param>
[System.Diagnostics.DebuggerDisplay("NamePositionAndPaused: {ToString(),nq}")]
internal readonly record struct NamePositionAndPaused(string? Name, double? Position, bool Paused);
