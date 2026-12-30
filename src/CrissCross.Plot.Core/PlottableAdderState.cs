// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>Which color comes next.</summary>
/// <param name="NextColorIndex">The place in the palette.</param>
internal readonly record struct PlottableAdderState(int NextColorIndex);
