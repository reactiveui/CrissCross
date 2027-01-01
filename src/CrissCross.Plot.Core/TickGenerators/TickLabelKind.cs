// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>What the tick labels made so far depend on.</summary>
/// <param name="Face">The face the labels are drawn in.</param>
/// <param name="Culture">The culture that writes the labels, or null before anything is asked.</param>
/// <param name="Vertical">Whether the labels are stacked rather than side by side.</param>
internal readonly record struct TickLabelKind(TickLabelFace Face, CultureInfo? Culture, bool Vertical);
