// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>ClearDataAllowsThePositionsAgain</c> and the tests like it compare: cleared, again matches, kept settings and is disposed.</summary>
/// <param name="Cleared">The cleared.</param>
/// <param name="AgainMatches">The again matches.</param>
/// <param name="KeptSettings">The kept settings.</param>
/// <param name="IsDisposed">The is disposed.</param>
[System.Diagnostics.DebuggerDisplay("ClearDataAllowsThePositionsAgainObservation: {ToString(),nq}")]
internal readonly record struct ClearDataAllowsThePositionsAgainObservation(int Cleared, bool AgainMatches, bool KeptSettings, bool IsDisposed);
