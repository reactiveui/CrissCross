// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ScatterOnUnknownAxisAddsNothing</c> and the tests like it compare: refused and added.</summary>
/// <param name="Refused">The refused.</param>
/// <param name="Added">The added.</param>
[System.Diagnostics.DebuggerDisplay("ScatterOnUnknownAxisAddsNothingRefusedAndAdded: {ToString(),nq}")]
internal readonly record struct ScatterOnUnknownAxisAddsNothingRefusedAndAdded(bool Refused, int Added);
