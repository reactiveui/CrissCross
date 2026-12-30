// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>GetLineUnderMouseFindsTheCrosshairLines</c> and the tests like it compare: first holds, second holds and none matches.</summary>
/// <param name="FirstHolds">The first holds.</param>
/// <param name="SecondHolds">The second holds.</param>
/// <param name="NoneMatches">The none matches.</param>
[System.Diagnostics.DebuggerDisplay("GetLineUnderMouseFindsTheCrosshairLinesObservation: {ToString(),nq}")]
internal readonly record struct GetLineUnderMouseFindsTheCrosshairLinesObservation(bool FirstHolds, bool SecondHolds, bool NoneMatches);
