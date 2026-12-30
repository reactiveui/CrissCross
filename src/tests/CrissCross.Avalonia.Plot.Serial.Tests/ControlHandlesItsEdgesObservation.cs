// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>ControlHandlesItsEdges</c> and the tests like it compare: same, no context, equality, no menu and hit.</summary>
/// <param name="Same">The same.</param>
/// <param name="NoContext">The no context.</param>
/// <param name="Equality">The equality.</param>
/// <param name="NoMenu">The no menu.</param>
/// <param name="Hit">The hit.</param>
[System.Diagnostics.DebuggerDisplay("ControlHandlesItsEdgesObservation: {ToString(),nq}")]
internal readonly record struct ControlHandlesItsEdgesObservation(bool Same, bool NoContext, bool Equality, bool NoMenu, bool Hit);
