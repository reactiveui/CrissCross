// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>What a modifier label worked out from the last tick labels.</summary>
/// <param name="Exponent">The power of ten taken out of the tick labels.</param>
internal readonly record struct TickModifierLabelState(int Exponent);
