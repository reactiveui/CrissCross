// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>Reads and changes the position of a plottable.</summary>
/// <param name="Get">Reads the position.</param>
/// <param name="Set">Changes the position.</param>
internal readonly record struct PositionAccessors(Func<Coordinates> Get, Action<Coordinates> Set);
